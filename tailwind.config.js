/** @type {import('tailwindcss').Config} */
export default {
  content: ['./index.html', './src/**/*.{ts,tsx}'],
  theme: {
    extend: {
      fontFamily: {
        sans: ['Inter', 'system-ui', '-apple-system', 'Segoe UI', 'sans-serif'],
      },
      colors: {
        brand: {
          50: '#eef7f4',
          100: '#d6ece4',
          200: '#aed9ca',
          300: '#7fbfab',
          400: '#529d88',
          500: '#33806c',
          600: '#236755',
          700: '#1c5245',
          800: '#174238',
          900: '#12312a',
        },
      },
    },
  },
  plugins: [],
}
