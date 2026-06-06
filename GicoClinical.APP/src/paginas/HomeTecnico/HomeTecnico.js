import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { Sidebar } from "../../componentes/Sidebar/Sidebar";
import { Topbar } from "../../componentes/Topbar/Topbar";
import style from "./HomeTecnico.module.css";
import {
  MdCalendarToday,
  MdNoteAlt,
  MdPsychology,
} from "react-icons/md";

export function HomeTecnico() {
  const [sidebarAberta, setSidebarAberta] = useState(false);
  const navigate = useNavigate();
  const usuarioLogado = JSON.parse(localStorage.getItem("usuarioLogado")) || {};
  const nome = usuarioLogado.nome || "Técnico";

  const cards = [
    {
      titulo: "Minhas Escalas",
      descricao: "Visualize suas escalas e pacientes atribuídos",
      icone: <MdCalendarToday />,
      link: "/tecnico/escalas",
      cor: "#1565c0",
    },
    {
      titulo: "Observações",
      descricao: "Registre observações sobre seus pacientes",
      icone: <MdNoteAlt />,
      link: "/tecnico/observacoes",
      cor: "#e65100",
    },
    {
      titulo: "Assistente IA - Burnout",
      descricao: "Orientações e suporte para seu bem-estar",
      icone: <MdPsychology />,
      link: "/tecnico/burnout",
      cor: "#6a1b9a",
    },
  ];

  return (
    <Sidebar perfil="TecnicoEnfermagem" aberto={sidebarAberta} onFechar={() => setSidebarAberta(false)}>
      <Topbar onToggleSidebar={() => setSidebarAberta(!sidebarAberta)} sidebarAberta={sidebarAberta}>
        <div className={style.container}>
          <div className={style.cabecalho}>
            <h1 className={style.titulo}>Olá, {nome.split(" ")[0]}!</h1>
            <p className={style.subtitulo}>O que você deseja fazer hoje?</p>
          </div>

          <div className={style.grid}>
            {cards.map((card) => (
              <div
                key={card.link}
                className={style.card}
                onClick={() => navigate(card.link)}
              >
                <div className={style.cardIcone} style={{ background: card.cor }}>
                  {card.icone}
                </div>
                <div className={style.cardTexto}>
                  <h3>{card.titulo}</h3>
                  <p>{card.descricao}</p>
                </div>
              </div>
            ))}
          </div>
        </div>
      </Topbar>
    </Sidebar>
  );
}