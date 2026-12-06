import { useFetcher } from 'react-router'
import type { deleteMessageAction } from './deleteMessageAction'

type Props = { messageId: string }

export default function DeleteMessageButton({ messageId }: Props) {
  const fetcher = useFetcher<typeof deleteMessageAction>()
  const deleting = fetcher.state !== 'idle'

  return (
    <fetcher.Form
      method="delete"
      action={`/messages/${messageId}`}
      onSubmit={(event) => {
        if (!confirm('Delete this message?')) event.preventDefault()
      }}
      className="message-delete"
    >
      <button type="submit" disabled={deleting}>
        {deleting ? 'Deleting…' : 'Delete'}
      </button>
      {fetcher.data && 'error' in fetcher.data && (
        <small role="alert">{fetcher.data.error}</small>
      )}
    </fetcher.Form>
  )
}