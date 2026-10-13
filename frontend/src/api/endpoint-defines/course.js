export const URL = {
  public: '/api/courses/public',
  list: '/api/courses',
  detail: (id) => `/api/courses/${id}`,
  save: '/api/courses',
  remove: (id) => `/api/courses/${id}`,
  submit: (id) => `/api/courses/${id}/submit`,
  approve: (id) => `/api/courses/${id}/approve`,
  reject: (id) => `/api/courses/${id}/reject`,
}
