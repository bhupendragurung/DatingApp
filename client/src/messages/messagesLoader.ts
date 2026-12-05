import type { LoaderFunctionArgs } from 'react-router'
import { getMessages, type MessageContainer } from './api/messages'

const containers: MessageContainer[] = ['inbox', 'outbox', 'unread']

export async function messagesLoader({ request }: LoaderFunctionArgs) {
  const params = new URL(request.url).searchParams
  const raw = params.get('container')
  const container = containers.find((c) => c === raw) ?? 'inbox'
  const page = Number(params.get('page')) || 1

  const messages = await getMessages(container, page)
  return { ...messages, container }
}