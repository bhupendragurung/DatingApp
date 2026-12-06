import type { ActionFunctionArgs } from 'react-router'
import { ApiError } from '../auth/api/client'
import { deleteMessage } from './api/messages'

export async function deleteMessageAction({ request, params }: ActionFunctionArgs) {
  const messageId = params.messageId
  if (!messageId) throw new Response('Not found', { status: 404 })
  if (request.method !== 'DELETE') throw new Response('Method not allowed', { status: 405 })

  try {
    await deleteMessage(messageId)
    return { ok: true }
  } catch (error) {
    if (error instanceof ApiError) {
      return { error: error.message }
    }
    throw error
  }
}