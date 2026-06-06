import { Link, useNavigate } from "react-router-dom";
import style from "./Sidebar.module.css";
import Logo from "../../assets/GicoClinical.png";
import {
  MdPeople,
  MdCalendarToday,
  MdNoteAlt,
  MdPsychology,
  MdLogout,
  MdHome,
} from "react-icons/md";

export function Sidebar({ children, perfil, aberto, onFechar }) {
  const navigate = useNavigate();

  const usuarioLogado = JSON.parse(localStorage.getItem("usuarioLogado")) || {};
  const nome = usuarioLogado.nome || "Usuário";

  const handleSair = () => {
    localStorage.removeItem("usuarioLogado");
    navigate("/login");
  };

  const itensChefe = [
    { texto: "Home", link: "/chefe/home", icone: <MdHome /> },
    { texto: "Controle de Técnicos", link: "/chefe/tecnicos", icone: <MdPeople /> },
    { texto: "Escala de Trabalho", link: "/chefe/escalas", icone: <MdCalendarToday /> },
    { texto: "Observações", link: "/chefe/observacoes", icone: <MdNoteAlt /> },
    { texto: "Assistente IA - Burnout", link: "/chefe/burnout", icone: <MdPsychology /> },
  ];

  const itensTecnico = [
    { texto: "Home", link: "/tecnico/home", icone: <MdHome /> },
    { texto: "Minhas Escalas", link: "/tecnico/escalas", icone: <MdCalendarToday /> },
    { texto: "Observações", link: "/tecnico/observacoes", icone: <MdNoteAlt /> },
    { texto: "Assistente IA - Burnout", link: "/tecnico/burnout", icone: <MdPsychology /> },
  ];

  const itens = perfil === "EnfermeiroChefe" ? itensChefe : itensTecnico;
  const homeLink = perfil === "EnfermeiroChefe" ? "/chefe/home" : "/tecnico/home";

  return (
    <div className={style.container}>
      {aberto && (
        <div className={style.overlay} onClick={onFechar} />
      )}

      <div className={`${style.sidebar} ${aberto ? style.aberto : ""}`}>
        <div className={style.sidebarHeader}>
          <Link to={homeLink} onClick={onFechar}>
            <img src={Logo} alt="GiCo Clinical" className={style.logo} />
          </Link>
          <hr className={style.linha} />
          <div className={style.usuarioInfo}>
            <div className={style.avatar}>
              {nome.charAt(0).toUpperCase()}
            </div>
            <span className={style.nomeUsuario}>{nome}</span>
          </div>
        </div>

        <div className={style.sidebarCorpo}>
          {itens.map((item) => (
            <Link
              key={item.link}
              to={item.link}
              className={style.item}
              onClick={onFechar}
            >
              <span className={style.itemIcone}>{item.icone}</span>
              <span className={style.itemTexto}>{item.texto}</span>
            </Link>
          ))}
        </div>

        <div className={style.sidebarFooter}>
          <button onClick={handleSair} className={style.botaoSair}>
            <MdLogout />
            <span>Sair</span>
          </button>
        </div>
      </div>

      <div className={style.conteudo}>
        {children}
      </div>
    </div>
  );
}