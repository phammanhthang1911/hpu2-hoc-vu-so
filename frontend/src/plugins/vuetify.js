import 'vuetify/styles'
import '@mdi/font/css/materialdesignicons.css'
import { createVuetify } from 'vuetify'

export default createVuetify({
  theme: {
    defaultTheme: 'light',
    themes: {
      light: {
        colors: {
          primary: '#a6192e',
          secondary: '#701020',
          teal: '#0d7c75',
          surface: '#ffffff',
          background: '#fbf8f8',
        },
      },
    },
  },
})
