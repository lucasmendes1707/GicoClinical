import { useState, useEffect } from "react";
import { Sidebar } from "../../componentes/Sidebar/Sidebar";
import { Topbar } from "../../componentes/Topbar/Topbar";
import style from "./ControleTecnicos.module.css";
import Table from "react-bootstrap/Table";
import Modal from "react-bootstrap/Modal";
import Button from "react-bootstrap/Button";
import Form from "react-bootstrap/Form";
import { MdEdit, MdDelete } from "react-icons/md";
import api from "../../services/api";

export function ControleTecnicos() {
  const [sidebarAberta, setSidebarAberta] = useState(false);
  const [tecnicos, setTecnicos] = useState([]);
  const [busca, setBusca] = useState("");
  const [filtro, setFiltro] = useState("Todos");
  const [mostrarModalCriar, setMostrarModalCriar] = useState(false);
  const [mostrarModalEditar, setMostrarModalEditar] = useState(false);
  const [mostrarModalDeletar, setMostrarModalDeletar] = useState(false);
  const [tecnicoSelecionado, setTecnicoSelecionado] = useState(null);
  const [novoTecnico, setNovoTecnico] = useState({
    nome: "",
    email: "",
    senha: "",
    ativo: true,
  });

  useEffect(() => {
    carregarTecnicos();
  }, []);

  const carregarTecnicos = async () => {
    try {
      const resposta = await api.get("/tecnico");
      setTecnicos(resposta.data);
    } catch (error) {
      console.error("Erro ao carregar técnicos:", error);
    }
  };

  const handleCriar = async () => {
    try {
      await api.post("/tecnico", novoTecnico);
      setMostrarModalCriar(false);
      setNovoTecnico({ nome: "", email: "", senha: "", ativo: true });
      carregarTecnicos();
    } catch (error) {
      console.error("Erro ao criar técnico:", error);
    }
  };

  const handleEditar = async () => {
    try {
      await api.put(`/tecnico/${tecnicoSelecionado.id}`, {
        nome: tecnicoSelecionado.nome,
        email: tecnicoSelecionado.email,
        ativo: tecnicoSelecionado.ativo,
      });
      setMostrarModalEditar(false);
      carregarTecnicos();
    } catch (error) {
      console.error("Erro ao editar técnico:", error);
    }
  };

  const handleDeletar = async () => {
    try {
      await api.delete(`/tecnico/${tecnicoSelecionado.id}`);
      setMostrarModalDeletar(false);
      carregarTecnicos();
    } catch (error) {
      console.error("Erro ao deletar técnico:", error);
    }
  };

  const tecnicosFiltrados = tecnicos.filter((t) => {
    const matchBusca =
      t.nome.toLowerCase().includes(busca.toLowerCase()) ||
      t.email.toLowerCase().includes(busca.toLowerCase());
    const matchFiltro =
      filtro === "Todos" ||
      (filtro === "Ativos" && t.ativo) ||
      (filtro === "Inativos" && !t.ativo);
    return matchBusca && matchFiltro;
  });

  return (
    <Sidebar perfil="EnfermeiroChefe" aberto={sidebarAberta} onFechar={() => setSidebarAberta(false)}>
      <Topbar onToggleSidebar={() => setSidebarAberta(!sidebarAberta)} sidebarAberta={sidebarAberta}>
        <div className={style.container}>
          <div className={style.cabecalho}>
            <div>
              <h1 className={style.titulo}>Controle de Técnicos de Enfermagem</h1>
              <p className={style.subtitulo}>Gerencie os técnicos cadastrados no sistema</p>
            </div>
            <button className={style.botaoNovo} onClick={() => setMostrarModalCriar(true)}>
              + Criar
            </button>
          </div>

          <div className={style.filtrosEBusca}>
            <div className={style.filtros}>
              {["Todos", "Ativos", "Inativos"].map((f) => (
                <button
                  key={f}
                  className={`${style.filtroBotao} ${filtro === f ? style.filtroAtivo : ""}`}
                  onClick={() => setFiltro(f)}
                >
                  {f} ({f === "Todos" ? tecnicos.length : f === "Ativos" ? tecnicos.filter(t => t.ativo).length : tecnicos.filter(t => !t.ativo).length})
                </button>
              ))}
            </div>

            <input
              type="text"
              placeholder="Buscar por nome ou email..."
              value={busca}
              onChange={(e) => setBusca(e.target.value)}
              className={style.inputBusca}
            />
          </div>

          <div className={style.tabela}>
            <Table responsive>
              <thead className={style.tabelaCabecalho}>
                <tr>
                  <th>Status</th>
                  <th>Nome</th>
                  <th>Email</th>
                  <th>Data de Cadastro</th>
                  <th>Ações</th>
                </tr>
              </thead>
              <tbody>
                {tecnicosFiltrados.map((tecnico) => (
                  <tr key={tecnico.id}>
                    <td>
                      <span className={tecnico.ativo ? style.statusAtivo : style.statusInativo}>
                        {tecnico.ativo ? "✓ Ativo" : "✗ Inativo"}
                      </span>
                    </td>
                    <td>{tecnico.nome}</td>
                    <td>{tecnico.email}</td>
                    <td>{new Date(tecnico.dataCadastro).toLocaleDateString("pt-BR")}</td>
                    <td>
                      <button
                        className={style.botaoEditar}
                        onClick={() => { setTecnicoSelecionado(tecnico); setMostrarModalEditar(true); }}
                      >
                        <MdEdit />
                      </button>
                      <button
                        className={style.botaoDeletar}
                        onClick={() => { setTecnicoSelecionado(tecnico); setMostrarModalDeletar(true); }}
                      >
                        <MdDelete />
                      </button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </Table>
          </div>
        </div>

        <Modal show={mostrarModalCriar} onHide={() => setMostrarModalCriar(false)}>
          <Modal.Header closeButton>
            <Modal.Title>Novo Técnico de Enfermagem</Modal.Title>
          </Modal.Header>
          <Modal.Body>
            <Form>
              <Form.Group className="mb-3">
                <Form.Label>Nome Completo *</Form.Label>
                <Form.Control
                  type="text"
                  placeholder="Nome do técnico"
                  value={novoTecnico.nome}
                  onChange={(e) => setNovoTecnico({ ...novoTecnico, nome: e.target.value })}
                />
              </Form.Group>
              <Form.Group className="mb-3">
                <Form.Label>Email *</Form.Label>
                <Form.Control
                  type="email"
                  placeholder="email@exemplo.com"
                  value={novoTecnico.email}
                  onChange={(e) => setNovoTecnico({ ...novoTecnico, email: e.target.value })}
                />
              </Form.Group>
              <Form.Group className="mb-3">
                <Form.Label>Senha *</Form.Label>
                <Form.Control
                  type="password"
                  placeholder="Mínimo 6 caracteres"
                  value={novoTecnico.senha}
                  onChange={(e) => setNovoTecnico({ ...novoTecnico, senha: e.target.value })}
                />
              </Form.Group>
              <Form.Check
                type="checkbox"
                label="Técnico ativo"
                checked={novoTecnico.ativo}
                onChange={(e) => setNovoTecnico({ ...novoTecnico, ativo: e.target.checked })}
              />
            </Form>
          </Modal.Body>
          <Modal.Footer>
            <Button variant="secondary" onClick={() => setMostrarModalCriar(false)}>Cancelar</Button>
            <Button variant="success" onClick={handleCriar}>Cadastrar</Button>
          </Modal.Footer>
        </Modal>

        <Modal show={mostrarModalEditar} onHide={() => setMostrarModalEditar(false)}>
          <Modal.Header closeButton>
            <Modal.Title>Editar Técnico</Modal.Title>
          </Modal.Header>
          <Modal.Body>
            {tecnicoSelecionado && (
              <Form>
                <Form.Group className="mb-3">
                  <Form.Label>Nome Completo *</Form.Label>
                  <Form.Control
                    type="text"
                    value={tecnicoSelecionado.nome}
                    onChange={(e) => setTecnicoSelecionado({ ...tecnicoSelecionado, nome: e.target.value })}
                  />
                </Form.Group>
                <Form.Group className="mb-3">
                  <Form.Label>Email *</Form.Label>
                  <Form.Control
                    type="email"
                    value={tecnicoSelecionado.email}
                    onChange={(e) => setTecnicoSelecionado({ ...tecnicoSelecionado, email: e.target.value })}
                  />
                </Form.Group>
                <Form.Check
                  type="checkbox"
                  label="Técnico ativo"
                  checked={tecnicoSelecionado.ativo}
                  onChange={(e) => setTecnicoSelecionado({ ...tecnicoSelecionado, ativo: e.target.checked })}
                />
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
            Tem certeza que deseja remover o técnico <strong>{tecnicoSelecionado?.nome}</strong>?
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