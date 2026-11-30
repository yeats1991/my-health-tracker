const CACHE = 'health-tracker-v2'

// registration.scope 在專案站會是 .../my-health-tracker/，本機 root 部署則是 /
const SCOPE = self.registration.scope

function scoped(path) {
  return new URL(path.replace(/^\//, ''), SCOPE).href
}

const PRECACHE_URLS = [
  'index.html',
  'favicon.svg',
  'pwa-192.png',
  'pwa-512.png',
  'pwa-maskable-512.png',
  'manifest.webmanifest'
].map(scoped)

self.addEventListener('install', (event) => {
  event.waitUntil(
    caches
      .open(CACHE)
      .then((cache) => cache.addAll(PRECACHE_URLS))
      .then(() => self.skipWaiting())
  )
})

self.addEventListener('activate', (event) => {
  event.waitUntil(
    caches
      .keys()
      .then((keys) => Promise.all(keys.filter((key) => key !== CACHE).map((key) => caches.delete(key))))
      .then(() => self.clients.claim())
  )
})

self.addEventListener('fetch', (event) => {
  const { request } = event
  if (request.method !== 'GET') return

  const url = new URL(request.url)
  if (url.origin !== self.location.origin) return
  if (url.pathname.endsWith('/sw.js') || url.pathname.includes('/mvc')) return

  if (request.mode === 'navigate') {
    event.respondWith(networkFirst(request, scoped('index.html')))
    return
  }

  if (url.pathname.includes('/assets/')) {
    event.respondWith(cacheFirst(request))
    return
  }

  event.respondWith(networkFirst(request))
})

async function cacheFirst(request) {
  const cached = await caches.match(request)
  if (cached) return cached

  const response = await fetch(request)
  await store(request, response)
  return response
}

async function networkFirst(request, fallbackUrl) {
  try {
    const response = await fetch(request)
    await store(request, response)
    return response
  } catch (error) {
    const cached = (await caches.match(request)) || (fallbackUrl ? await caches.match(fallbackUrl) : undefined)
    if (cached) return cached
    throw error
  }
}

async function store(request, response) {
  if (!response || !response.ok) return
  const cache = await caches.open(CACHE)
  await cache.put(request, response.clone())
}
