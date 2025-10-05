// script/login.js
const API = 'http://localhost:5194/api'; // ajuste se sua API mudou

document.getElementById('form-login').addEventListener('submit', async (e)=>{
  e.preventDefault();
  const email = document.getElementById('email').value.trim();
  const password = document.getElementById('password').value;
  if(!email||!password) return alert('Preencha ambos');

  // tenta no backend; se falhar usa mock (para demo)
  try {
    const res = await fetch(`${API}/auth/login`, {
      method:'POST',
      headers:{'Content-Type':'application/json'},
      body: JSON.stringify({ email, password })
    });
    if (!res.ok) {
      const json = await res.json().catch(()=>null);
      throw new Error(json?.message ?? `Erro ${res.status}`);
    }
    const user = await res.json();
    localStorage.setItem('user', JSON.stringify(user));
    location.href = 'carros.html';
  } catch (err) {
    console.warn('login api falhou, usando mock', err);
    // mock: salvar user simples
    const user = { id: 1, name: 'Usuário Demo', email };
    localStorage.setItem('user', JSON.stringify(user));
    location.href = 'carros.html';
  }
});
