import { useState, useEffect } from "react";
import { Sidebar } from "../../componentes/Sidebar/Sidebar";
import { Topbar } from "../../componentes/Topbar/Topbar";
import style from "./ObservacoesChefe.module.css";
import api from "../../services/api";

export function ObservacoesChefe() {
  const [sidebarAberta, setSidebarAberta] = useState(false);
  const [observacoes, setObservacoes] = useState([]);
  const [tecnicos, setTecnicos] = useState([]);
  const [busca, setBusca] = useState("");
  const [filtroTecnico, setFiltroTecnico] = useState("");
  const [filtroPrioridade, setFiltroPrioridade] = useState("");

  useEffect(() => {
    carregarObservacoes();
    carregarTecnicos();
  }, []);

  const carregarObservacoes = async () => {
    try {
      const resposta = await api.get("/observacao");
      setObservacoes(resposta.data);
    } catch (error) {
      console.error("Erro ao carregar observações:", error);
    }
  };

  const carregarTecnicos = async () => {
    try {
      const resposta = await api.get("/tecnico");
      setTecnicos(resposta.data);
    } catch (error) {
      console.error("Erro ao carregar técnicos:", error);
    }
  };

  const observacoesFiltradas = observacoes.filter((o) => {
    const matchBusca =
      o.nomePaciente.toLowerCase().includes(busca.toLowerCase()) ||
      o.quarto.toLowerCase().includes(busca.toLowerCase()) ||
      o.conteudo.toLowerCase().includes(busca.toLowerCase());
    const matchTecnico = filtroTecnico === "" || o.tecnicoEnfermagemId === parseInt(filtroTecnico);
    const matchPrioridade = filtroPrioridade === "" || o.prioridade === filtroPrioridade;
    return matchBusca && matchTecnico && matchPrioridade;
  });

  const corPrioridade = (prioridade) => {
    if (prioridade === "Alta") return style.prioridadeAlta;
    if (prioridade === "Media") return style.prioridadeMedia;
    return style.prioridadeBaixa;
  };

  return (
    <Sidebar perfil="EnfermeiroChefe" aberto={sidebarAberta} onFechar={() => setSidebarAberta(false)}>
      <Topbar onToggleSidebar={() => setSidebarAberta(!sidebarAberta)} sidebarAberta={sidebarAberta}>
        <div className={style.container}>
          <div className={style.cabecalho}>
            <div>
              <h1 className={style.titulo}>Observações</h1>
              <p className={style.subtitulo}>Visualize as observações registradas pelos técnicos</p>
            </div>
          </div>

          <div className={style.filtros}>
            <input
              type="text"
              placeholder="Paciente, quarto ou conteúdo..."
              value={busca}
              onChange={(e) => setBusca(e.target.value)}
              className={style.inputBusca}
            />

            <select
              value={filtroTecnico}
              onChange={(e) => setFiltroTecnico(e.target.value)}
              className={style.selectFiltro}
            >
              <option value="">Todos os técnicos</option>
              {tecnicos.map((t) => (
                <option key={t.id} value={t.id}>{t.nome}</option>
              ))}
            </select>

            <select
              value={filtroPrioridade}
              onChange={(e) => setFiltroPrioridade(e.target.value)}
              className={style.selectFiltro}
            >
              <option value="">Todas as prioridades</option>
              <option value="Alta">Alta</option>
              <option value="Media">Média</option>
              <option value="Baixa">Baixa</option>
            </select>
          </div>

          <div className={style.lista}>
            {observacoesFiltradas.length === 0 ? (
              <div className={style.semObservacoes}>
                Nenhuma observação encontrada.
              </div>
            ) : (
              observacoesFiltradas.map((o) => (
                <div key={o.id} className={style.card}>
                  <div className={style.cardCabecalho}>
                    <div className={style.cardInfo}>
                      <strong className={style.nomePaciente}>{o.nomePaciente}</strong>
                      <span className={style.quarto}>Quarto {o.quarto}</span>
                      <span className={corPrioridade(o.prioridade)}>{o.prioridade}</span>
                    </div>
                    <div className={style.cardMeta}>
                      <span className={style.tecnico}>{o.nomeTecnico}</span>
                      <span className={style.data}>
                        {new Date(o.dataHora).toLocaleString("pt-BR")}
                      </span>
                    </div>
                  </div>
                  <div className={style.cardConteudo}>
                    <p>{o.conteudo}</p>
                  </div>
                </div>
              ))
            )}
          </div>
        </div>
      </Topbar>
    </Sidebar>
  );
}