import { useState, useEffect } from "react";
import { Sidebar } from "../../componentes/Sidebar/Sidebar";
import { Topbar } from "../../componentes/Topbar/Topbar";
import style from "./EscalaChefe.module.css";
import Modal from "react-bootstrap/Modal";
import Button from "react-bootstrap/Button";
import Form from "react-bootstrap/Form";
import Table from "react-bootstrap/Table";
import { MdEdit, MdDelete } from "react-icons/md";
import api from "../../services/api";

export function EscalaChefe() {
  const [sidebarAberta, setSidebarAberta] = useState(false);
  const [escalas, setEscalas] = useState([]);
  const [tecnicos, setTecnicos] = useState([]);
  const [dataSelecionada, setDataSelecionada] = useState(
    new Date().toISOString().split("T")[0]
  );
  const [mostrarModalCriar, setMostrarModalCriar] = useState(false);
  const [mostrarModalDeletar, setMostrarModalDeletar] = useState(false);
  const [escalaSelecionada, setEscalaSelecionada] = useState(null);
  const [novaEscala, setNovaEscala] = useState({
    tecnicoEnfermagemId: "",
    bloco: 1,
    data: new Date().toISOString().split("T")[0],
    pacientes: [],
  });
  const [novoPaciente, setNovoPaciente] = useState({
    nome: "",
    quarto: "",
    condicao: "",
  });

  useEffect(() => {
    carregarTecnicos();
  }, []);

  useEffect(() => {
    carregarEscalas();
  }, [dataSelecionada]);

  const carregarEscalas = async () => {
    try {
      const resposta = await api.get(`/escala/por-data?data=${dataSelecionada}`);
      setEscalas(resposta.data);
    } catch (error) {
      console.error("Erro ao carregar escalas:", error);
    }
  };

  const carregarTecnicos = async () => {
    try {
      const resposta = await api.get("/tecnico");
      setTecnicos(resposta.data.filter((t) => t.ativo));
    } catch (error) {
      console.error("Erro ao carregar técnicos:", error);
    }
  };

  const handleAdicionarPaciente = () => {
    if (!novoPaciente.nome || !novoPaciente.quarto) {
      alert("Preencha o nome e o quarto do paciente.");
      return;
    }
    setNovaEscala({
      ...novaEscala,
      pacientes: [...novaEscala.pacientes, novoPaciente],
    });
    setNovoPaciente({ nome: "", quarto: "", condicao: "" });
  };

  const handleRemoverPaciente = (index) => {
    setNovaEscala({
      ...novaEscala,
      pacientes: novaEscala.pacientes.filter((_, i) => i !== index),
    });
  };

  const handleCriar = async () => {
    const payload = {
      tecnicoEnfermagemId: parseInt(novaEscala.tecnicoEnfermagemId),
      bloco: parseInt(novaEscala.bloco),
      data: novaEscala.data,
      pacientes: novaEscala.pacientes,
    };
    try {
      await api.post("/escala", payload);
      setMostrarModalCriar(false);
      setNovaEscala({
        tecnicoEnfermagemId: "",
        bloco: 1,
        data: new Date().toISOString().split("T")[0],
        pacientes: [],
      });
      carregarEscalas();
    } catch (error) {
      console.error("Erro ao criar escala:", error);
    }
  };

  const handleDeletar = async () => {
    try {
      await api.delete(`/escala/${escalaSelecionada.id}`);
      setMostrarModalDeletar(false);
      carregarEscalas();
    } catch (error) {
      console.error("Erro ao deletar escala:", error);
    }
  };

  return (
    <Sidebar perfil="EnfermeiroChefe" aberto={sidebarAberta} onFechar={() => setSidebarAberta(false)}>
      <Topbar onToggleSidebar={() => setSidebarAberta(!sidebarAberta)} sidebarAberta={sidebarAberta}>
        <div className={style.container}>
          <div className={style.cabecalho}>
            <div>
              <h1 className={style.titulo}>Escala de Trabalho</h1>
              <p className={style.subtitulo}>Gerencie as escalas e atribuição de pacientes</p>
            </div>
            <button className={style.botaoNovo} onClick={() => setMostrarModalCriar(true)}>
              + Nova Escala
            </button>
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
                  <th>Técnico</th>
                  <th>Bloco</th>
                  <th>Pacientes</th>
                  <th>Ações</th>
                </tr>
              </thead>
              <tbody>
                {escalas.length === 0 ? (
                  <tr>
                    <td colSpan={4} className={style.semDados}>
                      Nenhuma escala para esta data.
                    </td>
                  </tr>
                ) : (
                  escalas.map((escala) => (
                    <tr key={escala.id}>
                      <td><strong>{escala.nomeTecnico}</strong></td>
                      <td>Bloco {escala.bloco}</td>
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
                      <td>
                        <button
                          className={style.botaoDeletar}
                          onClick={() => { setEscalaSelecionada(escala); setMostrarModalDeletar(true); }}
                        >
                          <MdDelete />
                        </button>
                      </td>
                    </tr>
                  ))
                )}
              </tbody>
            </Table>
          </div>
        </div>

        <Modal show={mostrarModalCriar} onHide={() => setMostrarModalCriar(false)} size="lg">
          <Modal.Header closeButton>
            <Modal.Title>Nova Escala</Modal.Title>
          </Modal.Header>
          <Modal.Body>
            <Form>
              <div className={style.modalGrid}>
                <Form.Group className="mb-3">
                  <Form.Label>Técnico de Enfermagem *</Form.Label>
                  <Form.Select
                    value={novaEscala.tecnicoEnfermagemId}
                    onChange={(e) => setNovaEscala({ ...novaEscala, tecnicoEnfermagemId: e.target.value })}
                  >
                    <option value="">Selecione um técnico</option>
                    {tecnicos.map((t) => (
                      <option key={t.id} value={t.id}>{t.nome}</option>
                    ))}
                  </Form.Select>
                </Form.Group>

                <Form.Group className="mb-3">
                  <Form.Label>Bloco *</Form.Label>
                  <Form.Select
                    value={novaEscala.bloco}
                    onChange={(e) => setNovaEscala({ ...novaEscala, bloco: e.target.value })}
                  >
                    <option value={1}>Bloco A</option>
                    <option value={2}>Bloco B</option>
                    <option value={3}>Bloco C</option>
                    <option value={4}>Bloco D</option>
                  </Form.Select>
                </Form.Group>
              </div>

              <Form.Group className="mb-4">
                <Form.Label>Data *</Form.Label>
                <Form.Control
                  type="date"
                  value={novaEscala.data}
                  onChange={(e) => setNovaEscala({ ...novaEscala, data: e.target.value })}
                />
              </Form.Group>

              <div className={style.pacientesSection}>
                <div className={style.pacientesSectionCabecalho}>
                  <span>Pacientes Atribuídos</span>
                  <button
                    type="button"
                    className={style.botaoAdicionarPaciente}
                    onClick={handleAdicionarPaciente}
                  >
                    + Adicionar Paciente
                  </button>
                </div>

                <div className={style.novoPacienteForm}>
                  <Form.Control
                    type="text"
                    placeholder="Nome do paciente"
                    value={novoPaciente.nome}
                    onChange={(e) => setNovoPaciente({ ...novoPaciente, nome: e.target.value })}
                  />
                  <Form.Control
                    type="text"
                    placeholder="Quarto"
                    value={novoPaciente.quarto}
                    onChange={(e) => setNovoPaciente({ ...novoPaciente, quarto: e.target.value })}
                  />
                  <Form.Control
                    type="text"
                    placeholder="Condição"
                    value={novoPaciente.condicao}
                    onChange={(e) => setNovoPaciente({ ...novoPaciente, condicao: e.target.value })}
                  />
                </div>

                {novaEscala.pacientes.length === 0 ? (
                  <div className={style.semPaciente}>Nenhum paciente atribuído</div>
                ) : (
                  <div className={style.listaPacientes}>
                    {novaEscala.pacientes.map((p, index) => (
                      <div key={index} className={style.pacienteListaItem}>
                        <span><strong>{p.nome}</strong> — Quarto {p.quarto} • {p.condicao}</span>
                        <button
                          type="button"
                          className={style.botaoRemoverPaciente}
                          onClick={() => handleRemoverPaciente(index)}
                        >
                          ✕
                        </button>
                      </div>
                    ))}
                  </div>
                )}
              </div>
            </Form>
          </Modal.Body>
          <Modal.Footer>
            <Button variant="secondary" onClick={() => setMostrarModalCriar(false)}>Cancelar</Button>
            <Button variant="success" onClick={handleCriar}>Criar Escala</Button>
          </Modal.Footer>
        </Modal>

        <Modal show={mostrarModalDeletar} onHide={() => setMostrarModalDeletar(false)}>
          <Modal.Header closeButton>
            <Modal.Title>Confirmar exclusão</Modal.Title>
          </Modal.Header>
          <Modal.Body>
            Tem certeza que deseja remover a escala do técnico <strong>{escalaSelecionada?.nomeTecnico}</strong>?
          </Modal.Body>
          <Modal.Footer>
            <Button variant="secondary" onClick={() => setMostrarModalDeletar(false)}>Cancelar</Button>
            <Button variant="danger" onClick={handleDeletar}>Remover</Button>
          </Modal.Footer>
        </Modal>
      </Topbar>
    </Sidebar>
  );
}