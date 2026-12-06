import { Link, useLoaderData } from 'react-router'
import Pagination from '../members/Pagination'
import { timeAgo } from '../members/timeAgo'
import type { messagesLoader } from '../messages/messagesLoader'
import DeleteMessageButton from '../messages/DeleteMessageButton'

const tabs = [
  { container: 'inbox', label: 'Inbox' },
  { container: 'outbox', label: 'Outbox' },
  { container: 'unread', label: 'Unread' },
] as const

const emptyText = {
  inbox: 'Your inbox is empty.',
  outbox: "You haven't sent any messages yet.",
  unread: 'No unread messages.',
}

export default function MessagesPage() {
  const { items, page, totalPages, container } = useLoaderData<typeof messagesLoader>()
  const isOutbox = container === 'outbox'

  return (
    <section>
      <h1>Messages</h1>

      <nav className="tabs" aria-label="Message folders">
        {tabs.map((tab) => {
          const active = tab.container === container
          return (
            <Link
              key={tab.container}
              to={`?container=${tab.container}`}
              className={active ? 'active' : undefined}
              aria-current={active ? 'page' : undefined}
            >
              {tab.label}
            </Link>
          )
        })}
      </nav>

      {items.length === 0 ? (
        <p className="empty">{emptyText[container]}</p>
      ) : (
        <ul className="message-list">
          {items.map((message) => {
            const otherId = isOutbox ? message.recipientId : message.senderId
            const otherName = isOutbox ? message.recipientKnownAs : message.senderKnownAs
            const otherPhoto = isOutbox ? message.recipientPhotoUrl : message.senderPhotoUrl

            return (
              <li key={message.id} className="message-item">
                {otherPhoto ? (
                  <img src={otherPhoto} alt="" className="message-avatar" />
                ) : (
                  <div className="message-avatar" aria-hidden="true">
                    {otherName.charAt(0).toUpperCase()}
                  </div>
                )}
                <div className="message-body">
                  <p className="message-meta">
                    {isOutbox ? 'To' : 'From'}{' '}
                    <Link to={`/members/${otherId}`}>{otherName}</Link>
                    {' · '}
                    <time dateTime={message.sentAt}>{timeAgo(message.sentAt)}</time>
                  </p>
                  <p>{message.content}</p>
                </div>
                <DeleteMessageButton messageId={message.id} />
              </li>
            )
          })}
        </ul>
      )}

      <Pagination page={page} totalPages={totalPages} />
    </section>
  )
}
