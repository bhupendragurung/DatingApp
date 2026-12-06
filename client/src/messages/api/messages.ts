import { apiFetch } from '../../auth/api/client'
import type { PagedResult } from '../../members/api/members'

export type Message = {
  id: string
  senderId: string
  senderKnownAs: string
  senderPhotoUrl: string | null
  recipientId: string
  recipientKnownAs: string
  recipientPhotoUrl: string | null
  content: string
  dateRead: string | null
  sentAt: string
}

export type MessageContainer = 'inbox' | 'outbox' | 'unread'

export function getMessages(container: MessageContainer, page = 1): Promise<PagedResult<Message>> {
  const params = new URLSearchParams({ container, page: String(page) })
  return apiFetch<PagedResult<Message>>(`/messages?${params}`)
}

export function sendMessage(recipientId: string, content: string): Promise<Message> {
  return apiFetch<Message>('/messages', {
    method: 'POST',
    body: JSON.stringify({ recipientId, content }),
  })
}

export function deleteMessage(messageId: string): Promise<void> {
  return apiFetch<void>(`/messages/${encodeURIComponent(messageId)}`, { method: 'DELETE' })
}
