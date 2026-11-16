import { describe, expect, it } from 'vitest'
import {
  isBloodPressurePeriod,
  periodLabel,
  periodOrder
} from './bloodPressurePeriod.js'

describe('bloodPressurePeriod', () => {
  it('accepts known period ids', () => {
    expect(isBloodPressurePeriod('morning')).toBe(true)
    expect(isBloodPressurePeriod('night')).toBe(false)
  })

  it('maps label and order', () => {
    expect(periodLabel('noon')).toBe('中')
    expect(periodOrder('evening')).toBe(2)
  })
})
