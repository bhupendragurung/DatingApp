import type { ActionFunctionArgs } from 'react-router'
import { ApiError } from '../auth/api/client'
import { sendMessage } from './api/messages'

export async function sendMessageAction({ request }: ActionFunctionArgs) {
  if (request.method !== 'POST') throw new Response('Method not allowed', { status: 405 })

  const formData = await request.formData()
  const recipientId = String(formData.get('recipientId') ?? '')
  const content = String(formData.get('content') ?? '').trim()

  if (!content) return { error: 'Message cannot be empty.' }

  try {
    await sendMessage(recipientId, content)
    return { ok: true as const }
  } catch (error) {
    if (error instanceof ApiError) return { error: error.message }
    throw error
  }
}