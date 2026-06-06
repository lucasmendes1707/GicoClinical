import { useState, useRef, useEffect } from "react";
import { Sidebar } from "../../componentes/Sidebar/Sidebar";
import { Topbar } from "../../componentes/Topbar/Topbar";
import style from "./BurnoutTecnico.module.css";
import { MdSend, MdPsychology } from "react-icons/md";
import api from "../../services/api";

export function BurnoutTecnico() {
  const [sidebarAberta, setSidebarAberta] = useState(false);
  const [mensagens, setMensagens] = useState([
    {
      tipo: "ia",
      texto: "Olá! Sou seu assistente de apoio para questões relacionadas ao Burnout e bem-estar da equipe de enfermagem. Como posso ajudar você hoje?",
      hora: new Date().toLocaleTimeString("pt-BR", { hour: "2-digit", minute: "2-digit" }),
    },
  ]);
  const [inputMensagem, setInputMensagem] = useState("");
  const [carregando, setCarregando] = useState(false);
  const fimDaListaRef = useRef(null);

  const sugestoes = [
    "Como identificar sinais de burnout na equipe?",
    "Estratégias de prevenção de burnout",
    "Como melhorar o bem-estar da equipe?",
    "O que fazer quando identifico burnout?",
  ];

  useEffect(() => {
    fimDaListaRef.current?.scrollIntoView({ behavior: "smooth" });
  }, [mensagens]);

  const handleEnviar = async (texto) => {
    const mensagem = texto || inputMensagem;
    if (!mensagem.trim()) return;

    const horaAtual = new Date().toLocaleTimeString("pt-BR", {
      hour: "2-digit",
      minute: "2-digit",
    });

    setMensagens((prev) => [
      ...prev,
      { tipo: "usuario", texto: mensagem, hora: horaAtual },
    ]);
    setInputMensagem("");
    setCarregando(true);

    try {
      const resposta = await api.post("/burnout", {
        mensagem,
        perfil: "TecnicoEnfermagem",
      });
      setMensagens((prev) => [
        ...prev,
        {
          tipo: "ia",
          texto: resposta.data.resposta,
          hora: new Date().toLocaleTimeString("pt-BR", {
            hour: "2-digit",
            minute: "2-digit",
          }),
        },
      ]);
    } catch (error) {
      console.error("Erro ao enviar mensagem:", error);
      setMensagens((prev) => [
        ...prev,
        {
          tipo: "ia",
          texto: "Desculpe, ocorreu um erro ao processar sua mensagem. Tente novamente.",
          hora: horaAtual,
        },
      ]);
    } finally {
      setCarregando(false);
    }
  };

  const handleKeyPress = (e) => {
    if (e.key === "Enter" && !e.shiftKey) {
      e.preventDefault();
      handleEnviar();
    }
  };

  return (
    <Sidebar perfil="TecnicoEnfermagem" aberto={sidebarAberta} onFechar={() => setSidebarAberta(false)}>
      <Topbar onToggleSidebar={() => setSidebarAberta(!sidebarAberta)} sidebarAberta={sidebarAberta}>
        <div className={style.container}>
          <div className={style.cabecalho}>
            <MdPsychology className={style.cabecalhoIcone} />
            <div>
              <h1 className={style.titulo}>Assistente IA - Burnout</h1>
              <p className={style.subtitulo}>Orientações e suporte para gestão de burnout na equipe</p>
            </div>
          </div>

          <div className={style.sugestoes}>
            {sugestoes.map((s) => (
              <button
                key={s}
                className={style.sugestaoBotao}
                onClick={() => handleEnviar(s)}
              >
                {s}
              </button>
            ))}
          </div>

          <div className={style.chat}>
            <div className={style.mensagens}>
              {mensagens.map((m, index) => (
                <div
                  key={index}
                  className={`${style.mensagem} ${m.tipo === "usuario" ? style.mensagemUsuario : style.mensagemIA}`}
                >
                  {m.tipo === "ia" && (
                    <div className={style.iaAvatar}>
                      <MdPsychology />
                    </div>
                  )}
                  <div className={style.mensagemConteudo}>
                    <p>{m.texto}</p>
                    <span className={style.mensagemHora}>{m.hora}</span>
                  </div>
                </div>
              ))}

              {carregando && (
                <div className={`${style.mensagem} ${style.mensagemIA}`}>
                  <div className={style.iaAvatar}>
                    <MdPsychology />
                  </div>
                  <div className={style.mensagemConteudo}>
                    <div className={style.digitando}>
                      <span></span>
                      <span></span>
                      <span></span>
                    </div>
                  </div>
                </div>
              )}

              <div ref={fimDaListaRef} />
            </div>

            <div className={style.inputArea}>
              <textarea
                placeholder="Digite sua pergunta sobre burnout..."
                value={inputMensagem}
                onChange={(e) => setInputMensagem(e.target.value)}
                onKeyPress={handleKeyPress}
                className={style.input}
                rows={1}
              />
              <button
                className={style.botaoEnviar}
                onClick={() => handleEnviar()}
                disabled={carregando || !inputMensagem.trim()}
              >
                <MdSend />
              </button>
            </div>
          </div>
        </div>
      </Topbar>
    </Sidebar>
  );
}