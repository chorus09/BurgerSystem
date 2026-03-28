import express from 'express';
import cors from 'cors';
import dotenv from 'dotenv';
import multer from 'multer';
import pkg from 'pg';
import jwt from 'jsonwebtoken';
import { v2 as cloudinary } from 'cloudinary';
import path from 'path';
import { fileURLToPath } from 'url';

dotenv.config();
const { Pool } = pkg;
const __filename = fileURLToPath(import.meta.url);
const __dirname = path.dirname(__filename);

const app = express();
const upload = multer({ storage: multer.memoryStorage() });
const PORT = Number(process.env.PORT || 3000);
const JWT_SECRET = process.env.JWT_SECRET || 'change_me_secret';
const CLOUDINARY_FOLDER = process.env.CLOUDINARY_FOLDER || 'burger-ordering';

const pool = new Pool({
  connectionString: process.env.DATABASE_URL || 'postgresql://postgres:26061@localhost:5432/burger_ordering'
});

cloudinary.config({
  cloud_name: process.env.CLOUDINARY_CLOUD_NAME || 'dycuonao7',
  api_key: process.env.CLOUDINARY_API_KEY || '497441797681519',
  api_secret: process.env.CLOUDINARY_API_SECRET || 'ngW6p-U49DDQaTEvm6kqh1n6N3s'
});

app.use(cors());
app.use(express.json());
app.use(express.static(path.join(__dirname, 'public')));

function signUser(user) {
  return jwt.sign({ id: user.id, email: user.email, role: user.role, name: user.full_name }, JWT_SECRET, { expiresIn: '7d' });
}

function authRequired(req, res, next) {
  const authHeader = req.headers.authorization || '';
  const token = authHeader.startsWith('Bearer ') ? authHeader.slice(7) : null;
  if (!token) return res.status(401).json({ message: 'Autentificare necesară.' });
  try {
    req.user = jwt.verify(token, JWT_SECRET);
    next();
  } catch {
    res.status(401).json({ message: 'Sesiune invalidă.' });
  }
}

function requireRole(...roles) {
  return (req, res, next) => {
    if (!req.user || !roles.includes(req.user.role)) {
      return res.status(403).json({ message: 'Nu ai acces la această acțiune.' });
    }
    next();
  };
}

function buildPagination(pageRaw, pageSizeRaw, maxPageSize = 20) {
  const page = Math.max(parseInt(pageRaw, 10) || 1, 1);
  const pageSize = Math.min(Math.max(parseInt(pageSizeRaw, 10) || 6, 1), maxPageSize);
  const offset = (page - 1) * pageSize;
  return { page, pageSize, offset };
}

function uploadToCloudinary(fileBuffer, originalName) {
  return new Promise((resolve, reject) => {
    const stream = cloudinary.uploader.upload_stream(
      {
        folder: CLOUDINARY_FOLDER,
        resource_type: 'image',
        public_id: `${Date.now()}-${originalName.replace(/\.[^.]+$/, '').replace(/[^a-zA-Z0-9-_]/g, '-')}`
      },
      (error, result) => {
        if (error) reject(error);
        else resolve(result);
      }
    );
    stream.end(fileBuffer);
  });
}

app.post('/api/auth/login', async (req, res) => {
  const { email, password } = req.body || {};
  if (!email || !password) return res.status(400).json({ message: 'Email și parolă sunt obligatorii.' });
  const { rows } = await pool.query(
    'SELECT id, full_name, email, password_hash, role FROM users WHERE email = $1 AND is_active = TRUE LIMIT 1',
    [String(email).trim().toLowerCase()]
  );
  const user = rows[0];
  if (!user || user.password_hash !== password) {
    return res.status(401).json({ message: 'Date de autentificare incorecte.' });
  }
  const token = signUser(user);
  res.json({ token, user: { id: user.id, name: user.full_name, email: user.email, role: user.role } });
});

app.get('/api/products', async (req, res) => {
  const { search = '', category = 'all', availability = 'all', sort = 'newest' } = req.query;
  const { page, pageSize, offset } = buildPagination(req.query.page, req.query.pageSize, 24);
  const filters = [];
  const params = [];

  if (String(search).trim()) {
    params.push(`%${String(search).trim()}%`);
    filters.push(`(p.name ILIKE $${params.length} OR p.description ILIKE $${params.length})`);
  }
  if (category !== 'all') {
    params.push(category);
    filters.push(`p.category = $${params.length}`);
  }
  if (availability === 'available') filters.push('p.is_available = TRUE');
  if (availability === 'unavailable') filters.push('p.is_available = FALSE');

  const whereClause = filters.length ? `WHERE ${filters.join(' AND ')}` : '';
  const orderMap = {
    newest: 'p.created_at DESC',
    oldest: 'p.created_at ASC',
    price_asc: 'p.price ASC',
    price_desc: 'p.price DESC',
    name_asc: 'p.name ASC',
    name_desc: 'p.name DESC'
  };
  const orderBy = orderMap[sort] || orderMap.newest;

  const countResult = await pool.query(`SELECT COUNT(*)::int AS total FROM products p ${whereClause}`, params);
  params.push(pageSize, offset);
  const dataResult = await pool.query(
    `SELECT p.id, p.name, p.category, p.description, p.price, p.image_url, p.is_available, p.created_at
     FROM products p
     ${whereClause}
     ORDER BY ${orderBy}
     LIMIT $${params.length - 1} OFFSET $${params.length}`,
    params
  );
  const categoryResult = await pool.query('SELECT DISTINCT category FROM products ORDER BY category ASC');

  res.json({
    items: dataResult.rows,
    categories: categoryResult.rows.map((item) => item.category),
    pagination: {
      page,
      pageSize,
      totalItems: countResult.rows[0].total,
      totalPages: Math.max(Math.ceil(countResult.rows[0].total / pageSize), 1)
    }
  });
});

app.post('/api/products', authRequired, requireRole('admin'), upload.single('image'), async (req, res) => {
  const { name, category, description, price, isAvailable } = req.body;
  if (!name || !category || !description || !price || !req.file) {
    return res.status(400).json({ message: 'Completează toate câmpurile și atașează o imagine.' });
  }
  const uploadResult = await uploadToCloudinary(req.file.buffer, req.file.originalname);
  const { rows } = await pool.query(
    `INSERT INTO products (name, category, description, price, image_url, image_public_id, is_available, created_by_user_id)
     VALUES ($1, $2, $3, $4, $5, $6, $7, $8)
     RETURNING id, name, category, description, price, image_url, image_public_id, is_available, created_at`,
    [
      String(name).trim(),
      String(category).trim(),
      String(description).trim(),
      Number(price),
      uploadResult.secure_url,
      uploadResult.public_id,
      isAvailable === 'true' || isAvailable === true,
      req.user.id
    ]
  );
  res.status(201).json(rows[0]);
});

app.delete('/api/products/:id', authRequired, requireRole('admin'), async (req, res) => {
  const productId = Number(req.params.id);
  const { rows } = await pool.query('DELETE FROM products WHERE id = $1 RETURNING image_public_id', [productId]);
  if (!rows.length) return res.status(404).json({ message: 'Produsul nu a fost găsit.' });
  if (rows[0].image_public_id) {
    cloudinary.uploader.destroy(rows[0].image_public_id).catch(() => null);
  }
  res.json({ message: 'Produsul a fost șters.' });
});

app.post('/api/orders', authRequired, requireRole('user'), async (req, res) => {
  const { items } = req.body || {};
  if (!Array.isArray(items) || !items.length) return res.status(400).json({ message: 'Adaugă cel puțin un produs.' });

  const client = await pool.connect();
  try {
    await client.query('BEGIN');
    const productIds = items.map((item) => Number(item.productId)).filter(Boolean);
    const productResult = await client.query(
      'SELECT id, name, price, is_available FROM products WHERE id = ANY($1::int[])',
      [productIds]
    );
    const productMap = new Map(productResult.rows.map((row) => [row.id, row]));
    let totalAmount = 0;
    for (const item of items) {
      const product = productMap.get(Number(item.productId));
      const quantity = Math.max(Number(item.quantity) || 0, 1);
      if (!product || !product.is_available) throw new Error('Unul dintre produse nu este disponibil.');
      totalAmount += Number(product.price) * quantity;
    }

    const orderInsert = await client.query(
      'INSERT INTO orders (user_id, status, total_amount) VALUES ($1, $2, $3) RETURNING id, user_id, status, total_amount, created_at',
      [req.user.id, 'pending', totalAmount]
    );
    const order = orderInsert.rows[0];

    for (const item of items) {
      const product = productMap.get(Number(item.productId));
      const quantity = Math.max(Number(item.quantity) || 0, 1);
      await client.query(
        'INSERT INTO order_items (order_id, product_id, quantity, unit_price) VALUES ($1, $2, $3, $4)',
        [order.id, product.id, quantity, product.price]
      );
    }

    await client.query('COMMIT');
    res.status(201).json(order);
  } catch (error) {
    await client.query('ROLLBACK');
    res.status(400).json({ message: error.message || 'Comanda nu a putut fi creată.' });
  } finally {
    client.release();
  }
});

app.get('/api/orders', authRequired, async (req, res) => {
  const { status = 'all', search = '' } = req.query;
  const { page, pageSize, offset } = buildPagination(req.query.page, req.query.pageSize, 20);
  const filters = [];
  const params = [];

  if (req.user.role === 'user') {
    params.push(req.user.id);
    filters.push(`o.user_id = $${params.length}`);
  }
  if (status !== 'all') {
    params.push(status);
    filters.push(`o.status = $${params.length}`);
  }
  if (String(search).trim()) {
    params.push(`%${String(search).trim()}%`);
    filters.push(`(CAST(o.id AS TEXT) ILIKE $${params.length} OR u.email ILIKE $${params.length} OR u.full_name ILIKE $${params.length})`);
  }

  const whereClause = filters.length ? `WHERE ${filters.join(' AND ')}` : '';
  const countResult = await pool.query(
    `SELECT COUNT(*)::int AS total
     FROM orders o
     JOIN users u ON u.id = o.user_id
     ${whereClause}`,
    params
  );

  params.push(pageSize, offset);
  const orderResult = await pool.query(
    `SELECT o.id, o.status, o.total_amount, o.created_at,
            u.full_name AS customer_name, u.email AS customer_email,
            COALESCE(
              JSON_AGG(
                JSON_BUILD_OBJECT(
                  'productId', p.id,
                  'name', p.name,
                  'quantity', oi.quantity,
                  'unitPrice', oi.unit_price,
                  'lineTotal', oi.quantity * oi.unit_price
                )
                ORDER BY oi.id
              ) FILTER (WHERE oi.id IS NOT NULL), '[]'
            ) AS items
     FROM orders o
     JOIN users u ON u.id = o.user_id
     LEFT JOIN order_items oi ON oi.order_id = o.id
     LEFT JOIN products p ON p.id = oi.product_id
     ${whereClause}
     GROUP BY o.id, u.full_name, u.email
     ORDER BY o.created_at DESC
     LIMIT $${params.length - 1} OFFSET $${params.length}`,
    params
  );

  res.json({
    items: orderResult.rows,
    pagination: {
      page,
      pageSize,
      totalItems: countResult.rows[0].total,
      totalPages: Math.max(Math.ceil(countResult.rows[0].total / pageSize), 1)
    }
  });
});

app.patch('/api/orders/:id/admin-approve', authRequired, requireRole('admin'), async (req, res) => {
  const { rows } = await pool.query(
    `UPDATE orders
     SET status = 'approved_admin', admin_approved_at = NOW(), updated_at = NOW()
     WHERE id = $1 AND status = 'pending'
     RETURNING id, status`,
    [Number(req.params.id)]
  );
  if (!rows.length) return res.status(400).json({ message: 'Comanda nu poate fi aprobată de admin.' });
  res.json(rows[0]);
});

app.patch('/api/orders/:id/provider-approve', authRequired, requireRole('provider'), async (req, res) => {
  const { rows } = await pool.query(
    `UPDATE orders
     SET status = 'approved_provider', provider_approved_at = NOW(), updated_at = NOW()
     WHERE id = $1 AND status = 'approved_admin'
     RETURNING id, status`,
    [Number(req.params.id)]
  );
  if (!rows.length) return res.status(400).json({ message: 'Comanda nu poate fi aprobată de provider.' });
  res.json(rows[0]);
});

app.patch('/api/orders/:id/deliver', authRequired, requireRole('provider'), async (req, res) => {
  const { rows } = await pool.query(
    `UPDATE orders
     SET status = 'delivered', delivered_at = NOW(), updated_at = NOW()
     WHERE id = $1 AND status = 'approved_provider'
     RETURNING id, status`,
    [Number(req.params.id)]
  );
  if (!rows.length) return res.status(400).json({ message: 'Comanda nu poate fi marcată ca livrată.' });
  res.json(rows[0]);
});

app.get('/api/health', async (_req, res) => {
  await pool.query('SELECT 1');
  res.json({ ok: true });
});

app.get('*', (_req, res) => {
  res.sendFile(path.join(__dirname, 'public', 'index.html'));
});

app.use((error, _req, res, _next) => {
  console.error(error);
  res.status(500).json({ message: 'A apărut o eroare internă.' });
});

app.listen(PORT, () => {
  console.log(`Burger Ordering rulează pe http://localhost:${PORT}`);
});
