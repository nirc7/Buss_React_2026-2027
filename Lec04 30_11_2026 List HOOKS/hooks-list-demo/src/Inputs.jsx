

export default function Inputs(props) {

  let name = '';

  const btnAddPerson = () => {
    props.sendName(name);
  }

  const cngName = (e) => {
    name = e.target.value;
  }

  return (
    <div style={{ border: 'solid red 2px', margin: 10, padding: 10 }}>
      <h3>Inputs</h3>
      NAME: <input type="text" onChange={cngName} /> <br />
      <button onClick={btnAddPerson} >Add Person</button>
    </div>
  )
}
