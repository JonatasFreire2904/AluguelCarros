// script/register.js
const API = 'http://localhost:5194/api'; // ajuste se necessário

document.getElementById('form-register').addEventListener('submit', async e=>{
  e.preventDefault();
  const username = document.getElementById('username').value.trim();
  const email = document.getElementById('email').value.trim();
  const password = document.getElementById('password').value;
  if(!username||!email||!password) return alert('Preencha tudo');

  try {
    const res = await fetch(`${API}/auth/register`, {
      method:'POST',
      headers:{'Content-Type':'application/json'},
      body: JSON.stringify({ username, email, password })
    });
    if (!res.ok) {
      const err = await res.json().catch(()=>null);
      throw new Error(err?.message ?? `Erro ${res.status}`);
    }
    alert('Registrado com sucesso! Faça login.');
    location.href = 'login.html';
  } catch (err) {
    console.warn('register falhou:', err);
    alert('Erro ao registrar: ' + (err.message ?? err));
  }
});
