import { expect, test, vi } from 'vitest'
import { createApi } from '../src/services/http'

const client = createApi('https://localhost:7043/api/v1')
test('rejects a foreign request before dispatch', async () => {
  const adapter = vi.fn()
  await expect(client.get('https://other.invalid/', { adapter })).rejects.toThrow('Untrusted')
  expect(adapter).not.toHaveBeenCalled()
})
test.each([409, 428])('refreshes %i without replaying the write', async status => {
  const refreshItem = vi.fn()
  const adapter = vi.fn(async config => {
    expect(config.headers.get('If-Match')).toBe('"42"')
    throw { config, response: { status, data: { code: 'stale_version' } } }
  })
  await expect(client.put('/example', {}, { adapter, itemVersion: '42', refreshItem }))
    .rejects.toMatchObject({ requiresConfirmation: true })
  expect(adapter).toHaveBeenCalledTimes(1)
  expect(refreshItem).toHaveBeenCalledOnce()
})
