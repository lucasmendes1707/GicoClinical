import { BrowserRouter, Routes, Route, Navigate } from "react-router-dom";
import { Login } from "./paginas/Login/Login";
import "bootstrap/dist/css/bootstrap.min.css";
import { HomeChefe } from "./paginas/HomeChefe/HomeChefe";
import { HomeTecnico } from "./paginas/HomeTecnico/HomeTecnico";
import { ControleTecnicos } from "./paginas/ControleTecnicos/ControleTecnicos";
import { EscalaChefe } from "./paginas/EscalaChefe/EscalaChefe";
import { ObservacoesChefe } from "./paginas/ObservacoesChefe/ObservacoesChefe";
import { BurnoutChefe } from "./paginas/BurnoutChefe/BurnoutChefe";
import { EscalaTecnico } from "./paginas/EscalaTecnico/EscalaTecnico";
import { ObservacoesTecnico } from "./paginas/ObservacoesTecnico/ObservacoesTecnico";
import { BurnoutTecnico } from "./paginas/BurnoutTecnico/BurnoutTecnico";

function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/" element={<Navigate to="/login" />} />
        <Route path="/login" element={<Login />} />
        <Route path="/chefe/home" element={<HomeChefe />} />
        <Route path="/tecnico/home" element={<HomeTecnico />} />
        <Route path="/chefe/tecnicos" element={<ControleTecnicos />} />
        <Route path="/chefe/escalas" element={<EscalaChefe />} />
        <Route path="/chefe/observacoes" element={<ObservacoesChefe />} />
        <Route path="/chefe/burnout" element={<BurnoutChefe />} />
        <Route path="/tecnico/escalas" element={<EscalaTecnico />} />
        <Route path="/tecnico/observacoes" element={<ObservacoesTecnico />} />
        <Route path="/tecnico/burnout" element={<BurnoutTecnico />} />
      </Routes>
    </BrowserRouter>
  );
}

export default App;