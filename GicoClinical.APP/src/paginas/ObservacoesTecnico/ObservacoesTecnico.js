import { useState, useEffect } from "react";
import { Sidebar } from "../../componentes/Sidebar/Sidebar";
import { Topbar } from "../../componentes/Topbar/Topbar";
import style from "./ObservacoesTecnico.module.css";
import Modal from "react-bootstrap/Modal";
import Button from "react-bootstrap/Button";
import Form from "react-bootstrap/Form";
import { MdEdit, MdDelete } from "react-icons/md";
import api from "../../services/api";

export function ObservacoesTecnico() {
  const [sidebarAberta, setSidebarAberta] = useState(false);
  const [observacoes, setObservacoes] = useState([]);
  const [pacientes, setPacientes] = useState([]);
  const [mostrarModalCriar, setMostrarModalCriar] = useState(false);
  const [mostrarModalEditar, setMostrarModalEditar] = useState(false);
  const [mostrarModalDeletar, setMostrarModalDeletar] = useState(false);
  const [observacaoSelecionada, setObservacaoSelecionada] = useState(null);
  const [novaObservacao, setNovaObservacao] = useState({
    pacienteId: "",
    conteudo: "",
    prioridade: 1,
  });

  const usuarioLogado = JSON.parse(localStorage.getItem("usuarioLogado")) || {};
  const tecnicoId = usuarioLogado.tecnicoId;

  useEffect(() => {
    carregarObservacoes();
    carregarPacientes();
  }, []);

  const carregarObservacoes = async () => {
    try {
      const resposta = await api.get(`/observacao/por-tecnico/${tecnicoId}`);
      setObservacoes(resposta.data);
    } catch (error) {
      console.error("Erro ao carregar observações:", error);
    }
  };

  const carregarPacientes = async () => {
    try {
      const resposta = await api.get(`/escala/por-tecnico/${tecnicoId}`);
      const todosPacientes = resposta.data.flatMap((e) => e.pacientes);
      const pacientesUnicos = todosPacientes.filter(
        (p, index, self) => index === self.findIndex((t) => t.id === p.id)
      );
      setPacientes(pacientesUnicos);
    } catch (error) {
      console.error("Erro ao carregar pacientes:", error);
    }
  };

  const handleCriar = async () => {
    try {
      await api.post("/observacao", {
        tecnicoEnfermagemId: tecnicoId,
        pacienteId: parseInt(novaObservacao.pacienteId),
        conteudo: novaObservacao.conteudo,
        prioridade: parseInt(novaObservacao.prioridade),
      });
      setMostrarModalCriar(false);
      setNovaObservacao({ pacienteId: "", conteudo: "", prioridade: 1 });
      carregarObservacoes();
    } catch (error) {
      console.error("Erro ao criar observação:", error);
    }
  };

  const handleEditar = async () => {
    try {
      await api.put(`/observacao/${observacaoSelecionada.id}`, {
        conteudo: observacaoSelecionada.conteudo,
        prioridade: parseInt(
          observacaoSelecionada.prioridade === "Alta" ? 3 :
          observacaoSelecionada.prioridade === "Media" ? 2 : 1
        ),
      });
      setMostrarModalEditar(false);
      carregarObservacoes();
    } catch (error) {
      console.error("Erro ao editar observação:", error);
    }
  };

  const handleDeletar = async () => {
    try {
      await api.delete(`/observacao/${observacaoSelecionada.id}`);
      setMostrarModalDeletar(false);
      carregarObservacoes();
    } catch (error) {
      console.error("Erro ao deletar observação:", error);
    }
  };

  const corPrioridade = (prioridade) => {
    if (prioridade === "Alta") return style.prioridadeAlta;
    if (prioridade === "Media") return style.prioridadeMedia;
    return style.prioridadeBaixa;
  };

  return (
    <Sidebar perfil="TecnicoEnfermagem" aberto={sidebarAberta} onFechar={() => setSidebarAberta(false)}>
      <Topbar onToggleSidebar={() => setSidebarAberta(!sidebarAberta)} sidebarAberta={sidebarAberta}>
        <div className={style.container}>
          <div className={style.cabecalho}>
            <div>
              <h1 className={style.titulo}>Minhas Observações</h1>
              <p className={style.subtitulo}>Registre observações sobre seus pacientes</p>
            </div>
            <button className={style.botaoNovo} onClick={() => setMostrarModalCriar(true)}>
              + Nova Observação
            </button>
          </div>

          <div className={style.lista}>
            {observacoes.length === 0 ? (
              <div className={style.semObservacoes}>
                Nenhuma observação registrada ainda.
              </div>
            ) : (
              observacoes.map((o) => (
                <div key={o.id} className={style.card}>
                  <div className={style.cardCabecalho}>
                    <div className={style.cardInfo}>
                      <strong className={style.nomePaciente}>{o.nomePaciente}</strong>
                      <span className={style.quarto}>Quarto {o.quarto}</span>
                      <span className={corPrioridade(o.prioridade)}>{o.prioridade}</span>
                    </div>
                    <div className={style.cardAcoes}>
                      <span className={style.data}>
                        {new Date(o.dataHora).toLocaleString("pt-BR")}
                      </span>
                      <button
                        className={style.botaoEditar}
                        onClick={() => { setObservacaoSelecionada(o); setMostrarModalEditar(true); }}
                      >
                        <MdEdit />
                      </button>
                      <button
                        className={style.botaoDeletar}
                        onClick={() => { setObservacaoSelecionada(o); setMostrarModalDeletar(true); }}
                      >
                        <MdDelete />
                      </button>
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

        <Modal show={mostrarModalCriar} onHide={() => setMostrarModalCriar(false)}>
          <Modal.Header closeButton>
            <Modal.Title>Nova Observação</Modal.Title>
          </Modal.Header>
          <Modal.Body>
            <Form>
              <Form.Group className="mb-3">
                <Form.Label>Paciente *</Form.Label>
                <Form.Select
                  value={novaObservacao.pacienteId}
                  onChange={(e) => setNovaObservacao({ ...novaObservacao, pacienteId: e.target.value })}
                >
                  <option value="">Selecione um paciente</option>
                  {pacientes.map((p) => (
                    <option key={p.id} value={p.id}>
                      {p.nome} — Quarto {p.quarto}
                    </option>
                  ))}
                </Form.Select>
              </Form.Group>

              <Form.Group className="mb-3">
                <Form.Label>Prioridade *</Form.Label>
                <Form.Select
                  value={novaObservacao.prioridade}
                  onChange={(e) => setNovaObservacao({ ...novaObservacao, prioridade: e.target.value })}
                >
                  <option value={1}>Baixa</option>
                  <option value={2}>Média</option>
                  <option value={3}>Alta</option>
                </Form.Select>
              </Form.Group>

              <Form.Group className="mb-3">
                <Form.Label>Observação *</Form.Label>
                <Form.Control
                  as="textarea"
                  rows={4}
                  placeholder="Descreva a observação sobre o paciente..."
                  value={novaObservacao.conteudo}
                  onChange={(e) => setNovaObservacao({ ...novaObservacao, conteudo: e.target.value })}
                />
              </Form.Group>
            </Form>
          </Modal.Body>
          <Modal.Footer>
            <Button variant="secondary" onClick={() => setMostrarModalCriar(false)}>Cancelar</Button>
            <Button variant="success" onClick={handleCriar}>Salvar</Button>
          </Modal.Footer>
        </Modal>

        <Modal show={mostrarModalEditar} onHide={() => setMostrarModalEditar(false)}>
          <Modal.Header closeButton>
            <Modal.Title>Editar Observação</Modal.Title>
          </Modal.Header>
          <Modal.Body>
            {observacaoSelecionada && (
              <Form>
                <Form.Group className="mb-3">
                  <Form.Label>Paciente</Form.Label>
                  <Form.Control
                    type="text"
                    value={`${observacaoSelecionada.nomePaciente} — Quarto ${observacaoSelecionada.quarto}`}
                    disabled
                  />
                </Form.Group>

                <Form.Group className="mb-3">
                  <Form.Label>Prioridade *</Form.Label>
                  <Form.Select
                    value={observacaoSelecionada.prioridade}
                    onChange={(e) => setObservacaoSelecionada({ ...observacaoSelecionada, prioridade: e.target.value })}
                  >
                    <option value="Baixa">Baixa</option>
                    <option value="Media">Média</option>
                    <option value="Alta">Alta</option>
                  </Form.Select>
                </Form.Group>

                <Form.Group className="mb-3">
                  <Form.Label>Observação *</Form.Label>
                  <Form.Control
                    as="textarea"
                    rows={4}
                    value={observacaoSelecionada.conteudo}
                    onChange={(e) => setObservacaoSelecionada({ ...observacaoSelecionada, conteudo: e.target.value })}
                  />
                </Form.Group>
              </Form>
            )}
          </Modal.Body>
          <Modal.Footer>
            <Button variant="secondary" onClick={() => setMostrarModalEditar(false)}>Cancelar</Button>
            <Button variant="success" onClick={handleEditar}>Salvar</Button>
          </Modal.Footer>
        </Modal>

        <Modal show={mostrarModalDeletar} onHide={() => setMostrarModalDeletar(false)}>
          <Modal.Header closeButton>
            <Modal.Title>Confirmar exclusão</Modal.Title>
          </Modal.Header>
          <Modal.Body>
            Tem certeza que deseja remover esta observação?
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