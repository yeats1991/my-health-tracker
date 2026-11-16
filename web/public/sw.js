const CACHE = 'health-tracker-v1'

const PRECACHE_URLS = [
  '/index.html',
  '/favicon.svg',
  '/pwa-192.png',
  '/pwa-512.png',
  '/pwa-maskable-512.png',
  '/manifest.webmanifest'
]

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
  if (url.pathname === '/sw.js' || url.pathname.startsWith('/mvc')) return

  if (request.mode === 'navigate') {
    event.respondWith(networkFirst(request, '/index.html'))
    return
  }

  if (url.pathname.startsWith('/assets/')) {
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
