import { useState, useEffect } from "react";
import { Sidebar } from "../../componentes/Sidebar/Sidebar";
import { Topbar } from "../../componentes/Topbar/Topbar";
import style from "./EscalaTecnico.module.css";
import Table from "react-bootstrap/Table";
import api from "../../services/api";

export function EscalaTecnico() {
  const [sidebarAberta, setSidebarAberta] = useState(false);
  const [escalas, setEscalas] = useState([]);
  const [dataSelecionada, setDataSelecionada] = useState(
    new Date().toISOString().split("T")[0]
  );

  const usuarioLogado = JSON.parse(localStorage.getItem("usuarioLogado")) || {};
  const tecnicoId = usuarioLogado.tecnicoId;

  useEffect(() => {
    carregarEscalas();
  }, [dataSelecionada]);

  const carregarEscalas = async () => {
    try {
      const resposta = await api.get(`/escala/por-tecnico/${tecnicoId}`);
      const escalasDoDia = resposta.data.filter((e) => {
        const dataEscala = new Date(e.data).toISOString().split("T")[0];
        return dataEscala === dataSelecionada;
      });
      setEscalas(escalasDoDia);
    } catch (error) {
      console.error("Erro ao carregar escalas:", error);
    }
  };

  return (
    <Sidebar perfil="TecnicoEnfermagem" aberto={sidebarAberta} onFechar={() => setSidebarAberta(false)}>
      <Topbar onToggleSidebar={() => setSidebarAberta(!sidebarAberta)} sidebarAberta={sidebarAberta}>
        <div className={style.container}>
          <div className={style.cabecalho}>
            <h1 className={style.titulo}>Minhas Escalas</h1>
            <p className={style.subtitulo}>Visualize suas escalas e pacientes atribuídos</p>
          </div>

          <div className={style.seletorData}>
            <label className={style.labelData}>Selecionar Data</label>
            <input
              type="date"
              value={dataSelecionada}
              onChange={(e) => setDataSelecionada(e.target.value)}
              className={style.inputData}
            />
          </div>

          <div className={style.tabela}>
            <Table responsive>
              <thead className={style.tabelaCabecalho}>
                <tr>
                  <th>Bloco</th>
                  <th>Pacientes</th>
                </tr>
              </thead>
              <tbody>
                {escalas.length === 0 ? (
                  <tr>
                    <td colSpan={2} className={style.semDados}>
                      Nenhuma escala para esta data.
                    </td>
                  </tr>
                ) : (
                  escalas.map((escala) => (
                    <tr key={escala.id}>
                      <td><strong>Bloco {escala.bloco}</strong></td>
                      <td>
                        {escala.pacientes.length === 0 ? (
                          <span className={style.semPaciente}>Nenhum paciente</span>
                        ) : (
                          escala.pacientes.map((p) => (
                            <div key={p.id} className={style.pacienteItem}>
                              <strong>{p.nome}</strong> — Quarto {p.quarto} • {p.condicao}
                            </div>
                          ))
                        )}
                      </td>
                    </tr>
                  ))
                )}
              </tbody>
            </Table>
          </div>
        </div>
      </Topbar>
    </Sidebar>
  );
}