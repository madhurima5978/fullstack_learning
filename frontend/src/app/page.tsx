export default async function Home() {
  const response = await fetch("http://localhost:5081/api/Auth/test");

  const data = await response.text();

  return(
    <div>
      <h1>{data}</h1>
    </div>
  );
}