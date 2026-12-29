import 'bootstrap/dist/css/bootstrap.css'
import './App.css'
import {type FormEvent, useRef} from "react";

function App() {
const kursy = ["Programowanie w C#", "Angular dla początkujących", "Kurs Django"];

  const imieNazwiskoRef = useRef<HTMLInputElement>(null);
  const numerKursuRef = useRef<HTMLInputElement>(null);

  function zapisz(e: FormEvent<HTMLFormElement>) {
    e.preventDefault();

    console.log(imieNazwiskoRef.current.value);

    const numer = Number(numerKursuRef.current.value);
    if (numer > 0 && numer < 4) {
        console.log(kursy[numer - 1]);
    }
    else {
      console.log('Nieprawidłowy numer kursu')
    }
  }

  return (
    <>
      <h2>Liczba kursów {kursy.length}</h2>
      <ol>
        {kursy.map((kurs, index) => (
            <li key={index}>{kurs}</li>
        ))}
      </ol>

      <form onSubmit={zapisz}>
        <div className={"form-group"}>
          <label>Imię i nazwisko:</label>
          <input type="text" className={"form-control"} ref={imieNazwiskoRef} />
        </div>
        <div className={"form-group"}>
          <label>Numer kursu:</label>
          <input type="number" className={"form-control"} ref={numerKursuRef} />
        </div>
        <button type="submit">Zapisz do kursu</button>
      </form>
    </>
  )
}

export default App
