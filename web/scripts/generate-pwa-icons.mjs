import fs from 'node:fs'
import path from 'node:path'
import zlib from 'node:zlib'
import { fileURLToPath } from 'node:url'

const publicDir = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '../public')

const teal = [27, 107, 99, 255]
const cream = [246, 241, 232, 255]
const clear = [0, 0, 0, 0]

function crc32(buf) {
  let c = ~0
  for (let i = 0; i < buf.length; i++) {
    c ^= buf[i]
    for (let k = 0; k < 8; k++) c = (c >>> 1) ^ (0xedb88320 & -(c & 1))
  }
  return ~c >>> 0
}

function chunk(type, data) {
  const length = Buffer.alloc(4)
  length.writeUInt32BE(data.length)
  const typeBuf = Buffer.from(type)
  const crc = Buffer.alloc(4)
  crc.writeUInt32BE(crc32(Buffer.concat([typeBuf, data])))
  return Buffer.concat([length, typeBuf, data, crc])
}

function inDrop(nx, ny) {
  const cx = 0.5
  const cy = 0.62
  const radius = 0.2
  if ((nx - cx) ** 2 + (ny - cy) ** 2 <= radius ** 2) return true
  const top = 0.22
  if (ny < top || ny > cy) return false
  const t = (ny - top) / (cy - top)
  return Math.abs(nx - cx) <= radius * t
}

function inRoundedSquare(nx, ny) {
  const radius = 0.22
  const dx = Math.max(Math.abs(nx - 0.5) - (0.5 - radius), 0)
  const dy = Math.max(Math.abs(ny - 0.5) - (0.5 - radius), 0)
  return dx * dx + dy * dy <= radius * radius
}

function png(size, paint) {
  const stride = size * 4 + 1
  const raw = Buffer.alloc(stride * size)
  for (let y = 0; y < size; y++) {
    const row = y * stride
    raw[row] = 0
    for (let x = 0; x < size; x++) {
      const [r, g, b, a] = paint((x + 0.5) / size, (y + 0.5) / size)
      const i = row + 1 + x * 4
      raw[i] = r
      raw[i + 1] = g
      raw[i + 2] = b
      raw[i + 3] = a
    }
  }

  const ihdr = Buffer.alloc(13)
  ihdr.writeUInt32BE(size, 0)
  ihdr.writeUInt32BE(size, 4)
  ihdr[8] = 8
  ihdr[9] = 6
  const signature = Buffer.from([137, 80, 78, 71, 13, 10, 26, 10])
  return Buffer.concat([
    signature,
    chunk('IHDR', ihdr),
    chunk('IDAT', zlib.deflateSync(raw)),
    chunk('IEND', Buffer.alloc(0))
  ])
}

fs.mkdirSync(publicDir, { recursive: true })

fs.writeFileSync(
  path.join(publicDir, 'pwa-192.png'),
  png(192, (nx, ny) => (inRoundedSquare(nx, ny) ? (inDrop(nx, ny) ? cream : teal) : clear))
)
fs.writeFileSync(
  path.join(publicDir, 'pwa-512.png'),
  png(512, (nx, ny) => (inRoundedSquare(nx, ny) ? (inDrop(nx, ny) ? cream : teal) : clear))
)
fs.writeFileSync(
  path.join(publicDir, 'pwa-maskable-512.png'),
  png(512, (nx, ny) => {
    const sx = (nx - 0.5) / 0.62 + 0.5
    const sy = (ny - 0.5) / 0.62 + 0.5
    return sx >= 0 && sx <= 1 && sy >= 0 && sy <= 1 && inDrop(sx, sy) ? cream : teal
  })
)

const favicon = `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 32 32">
  <rect width="32" height="32" rx="7" fill="#1b6b63"/>
  <path fill="#f6f1e8" d="M16 6c2.2 3.4 6 7.2 6 11.2a6 6 0 1 1-12 0C10 13.2 13.8 9.4 16 6z"/>
</svg>
`
fs.writeFileSync(path.join(publicDir, 'favicon.svg'), favicon)
