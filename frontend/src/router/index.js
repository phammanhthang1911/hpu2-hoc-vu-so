import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '../store/auth'

const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', name: 'home', component: () => import('../pages/HomePage.vue'), meta: { public: true } },
    { path: '/login', name: 'login', component: () => import('../pages/LoginPage.vue'), meta: { public: true, guestOnly: true } },
    { path: '/dang-ky', name: 'register', component: () => import('../pages/RegisterPage.vue'), meta: { public: true, guestOnly: true } },
    {
      path: '/admin',
      component: () => import('../layouts/AdminLayout.vue'),
      meta: { roles: ['Admin', 'Lecturer'] },
      children: [
        { path: '', name: 'admin-home', component: () => import('../pages/admin/AdminHome.vue') },
        { path: 'khoa-hoc', name: 'admin-courses', component: () => import('../pages/admin/CoursesPage.vue') },
        { path: 'khoa-hoc/:id', name: 'admin-course', component: () => import('../pages/admin/CourseEditPage.vue') },
        { path: 'nguoi-dung', name: 'admin-users', component: () => import('../pages/admin/UsersPage.vue'), meta: { roles: ['Admin'] } },
      ],
    },
    {
      path: '/hoc',
      component: () => import('../layouts/LearnLayout.vue'),
      meta: { roles: ['Admin', 'Lecturer', 'Student'] },
      children: [
        { path: '', name: 'learn-home', component: () => import('../pages/learn/CatalogPage.vue') },
        { path: ':id', name: 'learn-course', component: () => import('../pages/learn/WatchPage.vue') },
      ],
    },
    { path: '/:pathMatch(.*)*', redirect: '/' },
  ],
})

router.beforeEach((to) => {
  const auth = useAuthStore()
  auth.syncFromStorage()

  const needRoles = [...to.matched].reverse().find((r) => r.meta.roles)?.meta.roles
  const isPublic = to.matched.every((r) => r.meta.public || r.meta.roles == null) && !needRoles

  if (needRoles) {
    if (!auth.isAuthed) {
      return { path: '/login', query: { next: to.fullPath } }
    }
    const role = auth.profile?.role
    if (!needRoles.includes(role)) {
      return role === 'Student' ? '/hoc' : auth.homePath
    }
  }

  if (to.meta.guestOnly && auth.isAuthed) {
    const next = typeof to.query.next === 'string' ? to.query.next : ''
    if (next.startsWith('/') && !next.startsWith('//')) return next
    return auth.homePath
  }

  return true
})

export default router
