/** @type {import('tailwindcss').Config} */
export default {
  content: ["./index.html", "./src/**/*.{js,ts,jsx,tsx}"],
  theme: {
    extend: {
      colors: {
        nexogris: '#F3F6F7',
        nexoverde: '#16A99A',
        nexoazul: '#102D3A',
        nexonaranja: '#F2A93B'
      }
    },
  },
  plugins: [],
}