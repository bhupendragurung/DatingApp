import { useEffect, useRef } from 'react'
import { useFetcher } from 'react-router'
import type { sendMessageAction } from './sendMessageAction'

type Props = { recipientId: string; recipientName: string }

export default function SendMessageForm({ recipientId, recipientName }: Props) {
  const fetcher = useFetcher<typeof sendMessageAction>()
  const formRef = useRef<HTMLFormElement>(null)
  const sending = fetcher.state !== 'idle'
  const sent = fetcher.state === 'idle' && fetcher.data !== undefined && 'ok' in fetcher.data

  useEffect(() => {
    if (sent) formRef.current?.reset()
  }, [sent])

  return (
    <fetcher.Form ref={formRef} method="post" action="/messages" className="send-message">
      <input type="hidden" name="recipientId" value={recipientId} />
      <label htmlFor="message-content">Send {recipientName} a message</label>
      <textarea id="message-content" name="content" rows={3} maxLength={2000} required />
      <button type="submit" disabled={sending}>
        {sending ? 'Sending…' : 'Send'}
      </button>
      {sent && <small role="status">Message sent.</small>}
      {fetcher.data && 'error' in fetcher.data && (
        <small role="alert">{fetcher.data.error}</small>
      )}
    </fetcher.Form>
  )
}