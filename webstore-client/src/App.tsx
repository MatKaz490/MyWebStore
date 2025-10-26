import { useEffect, useState } from "react";
import { getPing, queryProducts, createProduct, updateProduct, deleteProduct } from "./lib/api";
import "./App.css";

type Ping = { status: string; ts: string };
type Product = { id:number; sku:string; name:string; price:number; active:boolean };

export default function App(){
  const [ping,setPing]=useState<Ping|null>(null);
  const [items,setItems]=useState<Product[]>([]);
  const [total,setTotal]=useState(0);
  const [q,setQ]=useState("");
  const [take,setTake]=useState(20);
  const [err,setErr]=useState("");
  const [busy,setBusy]=useState(false);

  const [form,setForm]=useState<{id:number|null; sku:string; name:string; price:number|string; active:boolean}>({
    id:null, sku:"", name:"", price:"", active:true
  });

  async function load(skip=0){
    setBusy(true); setErr("");
    try{
      const res = await queryProducts(q.trim(), skip, take);
      setItems(res.items ?? []); setTotal(res.total ?? 0);
    }catch(e:any){ setErr(String(e)); }
    finally{ setBusy(false); }
  }

  useEffect(()=>{
    getPing().then(setPing).catch(()=>{});
    load();
  // eslint-disable-next-line react-hooks/exhaustive-deps
  },[]);

  function onEdit(p:Product){
    setForm({ id:p.id, sku:p.sku, name:p.name, price:p.price, active:p.active });
  }
  function onReset(){ setForm({ id:null, sku:"", name:"", price:"", active:true }); }

  async function onSubmit(e:React.FormEvent){
    e.preventDefault(); setErr("");
    const payload = { sku:form.sku.trim(), name:form.name.trim(), price:Number(form.price), active:!!form.active };
    if(!payload.sku || !payload.name || isNaN(payload.price)) { setErr("Uzupełnij: SKU, Name, Price."); return; }
    try{
      setBusy(true);
      if(form.id){ await updateProduct(form.id, payload); }
      else { await createProduct(payload); }
      onReset(); await load();
    }catch(e:any){ setErr(String(e)); }
    finally{ setBusy(false); }
  }

  async function onDelete(id:number){
    if(!confirm("Usunąć produkt?")) return;
    try{ setBusy(true); await deleteProduct(id); await load(); }
    catch(e:any){ setErr(String(e)); }
    finally{ setBusy(false); }
  }

  return (
    <main className="page">
      <section className="card">
        <header className="card__header">
          <div className="brand"><div className="logo">🛍️</div><h1>WebStore</h1></div>
          <div className={`pill ${ping?.status==='ok'?'pill--ok':'pill--warn'}`}>{ping ? `API: ${ping.status}` : "API: ..."}</div>
        </header>

        {err && <div className="alert">{err}</div>}

        <div className="toolbar">
          <input className="input" placeholder="Szukaj po nazwie lub SKU..." value={q} onChange={e=>setQ(e.target.value)} />
          <select className="input" value={take} onChange={e=>setTake(Number(e.target.value))}>
            {[10,20,50,100].map(n=><option key={n} value={n}>{n}/str</option>)}
          </select>
          <button className="btn" onClick={()=>load()} disabled={busy}>Szukaj</button>
          <button className="btn btn--ghost" onClick={()=>{ setQ(""); load(); }} disabled={busy}>Wyczyść</button>
          <span className="muted">{busy?"...":`wyników: ${total}`}</span>
        </div>

        <div className="grid">
          <div className="panel">
            <h3>Produkty</h3>
            {items.length ? (
              <ul className="list">
                {items.map(p=>(
                  <li key={p.id} className="list__item">
                    <div className="list__row">
                      <div>
                        <div className="list__title">{p.name}</div>
                        <div className="list__meta">
                          <span className="sku">{p.sku}</span>
                          {p.active ? <span className="tag">active</span> : <span className="tag tag--muted">inactive</span>}
                        </div>
                      </div>
                      <div className="price">{p.price.toFixed(2)} zł</div>
                    </div>
                    <div className="actions">
                      <button className="btn btn--tiny" onClick={()=>onEdit(p)} disabled={busy}>Edytuj</button>
                      <button className="btn btn--tiny btn--danger" onClick={()=>onDelete(p.id)} disabled={busy}>Usuń</button>
                    </div>
                  </li>
                ))}
              </ul>
            ) : <div className="empty">brak danych</div>}
          </div>

          <div className="panel">
            <h3>{form.id ? "Edytuj produkt" : "Dodaj produkt"}</h3>
            <form onSubmit={onSubmit} className="form">
              <label>SKU<input className="input" value={form.sku} onChange={e=>setForm({...form, sku:e.target.value})} /></label>
              <label>Nazwa<input className="input" value={form.name} onChange={e=>setForm({...form, name:e.target.value})} /></label>
              <label>Cena<input className="input" type="number" step="0.01" value={form.price} onChange={e=>setForm({...form, price:e.target.value})} /></label>
              <label className="check">
                <input type="checkbox" checked={form.active} onChange={e=>setForm({...form, active:e.target.checked})} />
                <span>Aktywny</span>
              </label>
              <div className="form__actions">
                <button className="btn" type="submit" disabled={busy}>{form.id ? "Zapisz" : "Dodaj"}</button>
                <button className="btn btn--ghost" type="button" onClick={onReset} disabled={busy}>Wyczyść</button>
              </div>
            </form>
          </div>
        </div>
      </section>
      <footer className="foot">Vite + React + .NET 8</footer>
    </main>
  );
}
