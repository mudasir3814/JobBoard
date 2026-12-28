import { test, expect, vi } from 'vitest'
import { fireEvent, render, screen } from '@testing-library/react'
import { AppLayout } from '../src/layouts/AppLayout'

test('shows an empty workspace and checks readiness', async () => {
  render(<AppLayout check={async () => true} />)
  expect(screen.getByRole('main')).toBeTruthy()
  expect(screen.getByText('No activity yet')).toBeTruthy()
  expect(await screen.findByText('Connected')).toBeTruthy()
})
test('announces failure and supports retry', async () => {
  const check = vi.fn().mockRejectedValueOnce(new Error()).mockResolvedValue(true)
  render(<AppLayout check={check} />)
  expect(screen.getByRole('status').textContent).toContain('Checking')
  expect(await screen.findByRole('alert')).toBeTruthy()
  fireEvent.click(screen.getByRole('button', {name:'Retry'}))
  expect(await screen.findByText('Connected')).toBeTruthy()
  expect(check).toHaveBeenCalledTimes(2)
})
test('an unready service never displays success', async () => {
  render(<AppLayout check={async () => false} />)
  expect(await screen.findByText('Unavailable')).toBeTruthy()
  expect(screen.queryByText('Connected')).toBeNull()
})
test('the retry and navigation controls remain keyboard reachable', async () => {
  render(<AppLayout check={async () => false} />)
  const retry = await screen.findByRole('button', { name: 'Retry' })
  const link = screen.getByRole('link', { name: 'Service status' })
  link.focus()
  expect(document.activeElement).toBe(link)
  retry.focus()
  expect(document.activeElement).toBe(retry)
})
