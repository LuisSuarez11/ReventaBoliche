import { useState } from 'react';
import { entradasApi } from '../api/endpoints';
import { Alert, Input } from '../components/ui';
import { required } from '../utils/validators';

export default function AdminPuerta() {
  const [codigo, setCodigo] = useState('');
  const [error, setError] = useState('');
  const [msg, setMsg] = useState(null);

  const validar = async (e) => {
    e.preventDefault();
    const err = required(codigo, 'El código');
    setError(err);
    setMsg(null);
    if (err) return;
    try {
      const ent = await entradasApi.validar(codigo.trim());
      setMsg({ type: 'success', text: `Entrada válida: ${ent.evento} (${ent.propietario}). Ahora figura como Usada.` });
      setCodigo('');
    } catch (er) {
      setMsg({ type: 'error', text: er.message });
    }
  };

  return (
    <>
      <h1>Validar entrada en puerta</h1>
      <form className="card narrow-left" onSubmit={validar} noValidate>
        <Input label="Código de la entrada" name="codigo" value={codigo} onChange={(e) => setCodigo(e.target.value)} error={error} />
        <button type="submit">Validar</button>
      </form>
      <Alert type={msg?.type}>{msg?.text}</Alert>
    </>
  );
}
