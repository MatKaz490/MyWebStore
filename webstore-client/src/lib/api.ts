export async function getPing(){
  const r = await fetch("/api/ping"); if(!r.ok) throw new Error("ping"); return r.json();
}
export async function getProducts(){
  const r = await fetch("/api/products"); if(!r.ok) throw new Error("products"); return r.json();
}
export async function queryProducts(q:string, skip=0, take=20){
  const u = new URL("/api/products/query", location.origin);
  if(q) u.searchParams.set("q", q);
  u.searchParams.set("skip", String(skip));
  u.searchParams.set("take", String(take));
  const r = await fetch(u.toString()); if(!r.ok) throw new Error("query"); return r.json();
}
export async function createProduct(dto:{sku:string;name:string;price:number;active:boolean}){
  const r = await fetch("/api/products", {method:"POST", headers:{"Content-Type":"application/json"}, body:JSON.stringify(dto)});
  if(!r.ok) throw new Error("create"); return r.json();
}
export async function updateProduct(id:number, vm:{sku:string;name:string;price:number;active:boolean}){
  const r = await fetch(`/api/products/${id}`, {method:"PUT", headers:{"Content-Type":"application/json"}, body:JSON.stringify(vm)});
  if(!r.ok) throw new Error("update"); return r.json();
}
export async function deleteProduct(id:number){
  const r = await fetch(`/api/products/${id}`, {method:"DELETE"});
  if(!r.ok) throw new Error("delete"); return true;
}
