export async function getPing(){ const r=await fetch("/api/ping"); if(!r.ok) throw new Error("ping"); return r.json(); }
export async function getProducts(){ const r=await fetch("/api/products"); if(!r.ok) throw new Error("products"); return r.json(); }
