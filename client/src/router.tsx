import { createBrowserRouter, type RouteObject } from 'react-router'
import Layout from './components/Layout'
import HomePage from './pages/HomePage'
import NotFoundPage from './pages/NotFoundPage'
import LoginPage from './pages/LoginPage'
import { loginAction } from './auth/loginAction'
import RegisterPage from './pages/RegisterPage'
import { registerAction } from './auth/registerAction'
import MembersPage from './pages/MembersPage'
import { requireAuth } from './auth/guards'
import { rootLoader } from './auth/rootLoader'
import { logoutAction } from './auth/logoutAction'
import ErrorPage from './pages/ErrorPage'
import { membersLoader } from './members/membersLoader'
import MemberDetailPage from './pages/MemberDetailPage'
import { memberDetailLoader } from './members/memberDetailLoader'
import EditProfilePage from './pages/EditProfilePage'
import { editProfileLoader } from './members/editProfileLoader'
import { editProfileAction } from './members/editProfileAction'
import { uploadPhotoAction } from './members/uploadPhotoAction'
import { photoAction } from './members/photoAction'
import { likeAction } from './likes/likeAction'
import LikesPage from './pages/LikesPage'
import { likesLoader } from './likes/likesLoader'
import MessagesPage from './pages/MessagesPage'
import { messagesLoader } from './messages/messagesLoader'
import { deleteMessageAction } from './messages/deleteMessageAction'
import { sendMessageAction } from './messages/sendMessageAction'

export const routes: RouteObject[] = [
  {
    id: 'root',
    path: '/',
    element: <Layout />,
    loader: rootLoader,
    hydrateFallbackElement: <p>Loading…</p>,
    children: [
      {
        errorElement: <ErrorPage />,
        children: [
          { index: true, element: <HomePage /> },
          { path: '*', element: <NotFoundPage /> },
          { path: 'login', element: <LoginPage />, action: loginAction },
          { path: 'register', element: <RegisterPage />, action: registerAction },
          { path: 'logout', action: logoutAction },
          {
            loader: requireAuth,
            children: [
              { path: 'members', element: <MembersPage />, loader: membersLoader },
              { path: 'members/:id', element: <MemberDetailPage />, loader: memberDetailLoader },
              { path: 'profile/edit', element: <EditProfilePage />, loader: editProfileLoader, action: editProfileAction },
              { path: 'profile/photos', action: uploadPhotoAction },
              { path: 'profile/photos/:photoId', action: photoAction },
              { path: 'likes', element: <LikesPage />, loader: likesLoader },
              { path: 'likes/:targetUserId', action: likeAction },
              { path: 'messages', element: <MessagesPage />, loader: messagesLoader,action: sendMessageAction },
              { path: 'messages/:messageId', action: deleteMessageAction },
            ],
          },
        ],
      },
    ],
  },
]

export const router = createBrowserRouter(routes)