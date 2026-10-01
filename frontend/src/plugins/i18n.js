import { createI18n } from 'vue-i18n'

export default createI18n({
  legacy: false,
  locale: 'vi',
  fallbackLocale: 'en',
  messages: {
    vi: {
      app: 'Bình dân học vụ số',
      login: 'Đăng nhập',
      logout: 'Đăng xuất',
      dashboard: 'Tổng quan',
      items: 'Danh mục',
      email: 'Email',
      password: 'Mật khẩu',
      save: 'Lưu',
      delete: 'Xóa',
      add: 'Thêm',
    },
    en: {
      app: 'HPU2',
      login: 'Sign in',
      logout: 'Sign out',
      dashboard: 'Dashboard',
      items: 'Categories',
      email: 'Email',
      password: 'Password',
      save: 'Save',
      delete: 'Delete',
      add: 'Add',
    },
  },
})
