import { describe, expect, it } from 'vitest'
import { formatDate, formatMonth, formatNumber, toMonthKey } from './format.js'

describe('formatDate', () => {
  it('formats ISO date as yyyy/mm/dd', () => {
    expect(formatDate('2026-11-16')).toBe('2026/11/16')
  })

  it('returns dash for empty', () => {
    expect(formatDate('')).toBe('—')
  })
})

describe('formatMonth', () => {
  it('formats YYYY-MM', () => {
    expect(formatMonth('2026-11')).toBe('2026/11')
  })

  it('returns dash for invalid', () => {
    expect(formatMonth('2026-1')).toBe('—')
  })
})

describe('toMonthKey', () => {
  it('takes first seven chars', () => {
    expect(toMonthKey('2026-11-16')).toBe('2026-11')
  })
})

describe('formatNumber', () => {
  it('keeps integers as-is', () => {
    expect(formatNumber(120)).toBe('120')
  })

  it('trims trailing zeros', () => {
    expect(formatNumber(1.5)).toBe('1.5')
  })
})
