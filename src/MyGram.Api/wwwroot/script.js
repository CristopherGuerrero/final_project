function showSection(id){
  document.querySelectorAll('main > section').forEach(s=>{s.classList.add('hidden-section');s.classList.remove('active-section');});
  document.getElementById(id).classList.remove('hidden-section');
  document.getElementById(id).classList.add('active-section');
}
document.getElementById('nav-home').onclick = () => { showSection('home-section'); loadPosts(); };
document.getElementById('nav-upload').onclick = () => showSection('upload-section');
document.getElementById('nav-analysis').onclick = async () => { showSection('analysis-section'); await loadAnalysis(); };

async function loadPosts(){
  const res = await fetch('/api/posts'); const posts = await res.json();
  const c = document.getElementById('posts-container'); c.innerHTML='';
  if(posts.length===0){ c.innerHTML = "<p style='text-align:center;color:#888'>¡Aún no hay publicaciones!</p>"; return; }
  posts.slice().reverse().forEach(p => {
    const el = document.createElement('div'); el.className='post';
    el.innerHTML = `<img src="${p.imageBase64}" alt="img"/><div class="post-info"><p class="post-caption">${p.caption}</p><p class="post-location">${p.location??''}</p><small class="post-date">${new Date(p.date).toLocaleString()}</small></div>`;
    c.appendChild(el);
  });
}
loadPosts();

const uploadForm = document.getElementById('upload-form');
const imageInput = document.getElementById('post-image');
const captionInput = document.getElementById('post-caption');
const dateInput = document.getElementById('post-date');
const locationInput = document.getElementById('post-location');
const previewDiv = document.getElementById('image-preview');

imageInput.addEventListener('change', () => {
  const f = imageInput.files[0]; if(!f){ previewDiv.innerHTML=''; return; }
  const r = new FileReader(); r.onload = e => { previewDiv.innerHTML = '<img class="preview-image" style="max-width:100%" src="'+e.target.result+'"/>'; }; r.readAsDataURL(f);
});

uploadForm.addEventListener('submit', async e => {
  e.preventDefault();
  const f = imageInput.files[0]; if(!f){ alert('Selecciona una imagen'); return; }
  const r = new FileReader();
  r.onload = async e2 => {
    const dto = { caption: captionInput.value, imageBase64: e2.target.result, date: dateInput.value || new Date().toISOString(), location: locationInput.value };
    await fetch('/api/posts', { method:'POST', headers:{'Content-Type':'application/json'}, body: JSON.stringify(dto)});
    uploadForm.reset(); previewDiv.innerHTML=''; showSection('home-section'); loadPosts();
  };
  r.readAsDataURL(f);
});

async function loadAnalysis(){
  const res = await fetch('/api/analysis'); const data = await res.json();
  document.getElementById('analysis-json').textContent = JSON.stringify(data, null, 2);
}
