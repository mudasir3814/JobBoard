import { test, expect } from 'vitest'
import { render, screen } from '@testing-library/react'
import { Brand } from '../src/components/Brand'

test('renders the application name independently of its icon', () => {
  render(<Brand />)
  expect(screen.getByText('Job Board')).toBeTruthy()
})
