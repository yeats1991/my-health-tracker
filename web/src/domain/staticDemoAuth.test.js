import { describe, expect, it } from 'vitest'
import { validateStaticDemoCredentials } from './staticDemoAuth'

describe('validateStaticDemoCredentials', () => {
  it('接受 demo / demo', () => {
    expect(validateStaticDemoCredentials('demo', 'demo')).toBe(true)
  })

  it('拒絕其他組合', () => {
    expect(validateStaticDemoCredentials('demo', 'wrong')).toBe(false)
    expect(validateStaticDemoCredentials('', '')).toBe(false)
  })
})
