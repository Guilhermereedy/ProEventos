import { writeFile } from 'node:fs/promises';
import { fileURLToPath } from 'node:url';
import { dirname, resolve } from 'node:path';

const apiBaseUrl = process.env.API_BASE_URL?.trim().replace(/\/+$/, '');

if (!apiBaseUrl || !apiBaseUrl.startsWith('https://')) {
  throw new Error('Configure API_BASE_URL com a URL HTTPS da API ProEventos antes do build de produção.');
}

const projectRoot = resolve(dirname(fileURLToPath(import.meta.url)), '..');
await writeFile(
  resolve(projectRoot, 'public/runtime-config.json'),
  `${JSON.stringify({ apiBaseUrl }, null, 2)}\n`,
  'utf8'
);
