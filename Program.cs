using AULA_15._06.Models;

//1
// Aluno aluno = new Aluno();
// aluno.Nome = "Lau";
// aluno.matricula = 7;
// aluno.Nota = 9;
// Console.WriteLine("o nome do aluno é: " +aluno.Nome);
// Console.WriteLine("a matricula do aluno é: " +aluno.matricula);
// Console.WriteLine("a nota do aluno é: " + aluno.Nota);


//2
// Produto produto = new Produto();
// produto.Nome = "Celular";
// produto.Preco = 1500.00;
// produto.Quantidade = 5;
// Console.WriteLine("Nome: " + produto.Nome);
// Console.WriteLine("Preço: R$ " + produto.Preco);
// Console.WriteLine("Quantidade: " + produto.Quantidade);
// Console.WriteLine("\n--- Testando preço negativo ---");
// produto.Preco = -100.00;
// Console.WriteLine("\nPreço continua sendo: R$ " + produto.Preco);


//3
// Livro livro = new Livro();
// livro.Titulo = "O Pequeno Príncipe";
// livro.Autor = "Antoine de Saint-Exupéry";
// livro.NumeroPaginas = 96;
// Console.WriteLine("=== DADOS DO LIVRO ===");
// Console.WriteLine("Título: " + livro.Titulo);
// Console.WriteLine("Autor: " + livro.Autor);
// Console.WriteLine("Número de Páginas: " + livro.NumeroPaginas);


//4
// ContaBancaria conta = new ContaBancaria("12345-6", 1000);

// Console.WriteLine("=== DADOS DA CONTA ===");
// Console.WriteLine("Número da Conta: " + conta.NumeroConta);
// Console.WriteLine("Saldo: R$ " + conta.Saldo);

// Console.WriteLine("\n=== TESTANDO DEPÓSITO ===");
// conta.Depositar(500);
// Console.WriteLine("Novo saldo: R$ " + conta.Saldo);

// Console.WriteLine("\n=== TESTANDO SAQUE ===");
// conta.Sacar(200);
// Console.WriteLine("Novo saldo: R$ " + conta.Saldo);

// Console.WriteLine("\n=== TESTANDO SAQUE MAIOR QUE O SALDO ===");
// conta.Sacar(2000);
// Console.WriteLine("Saldo continua: R$ " + conta.Saldo);

// Console.WriteLine("\n=== TESTANDO DEPÓSITO NEGATIVO ===");
// conta.Depositar(-100);
// Console.WriteLine("Saldo continua: R$ " + conta.Saldo);


//5
// Carro carro1 = new Carro("Fiat", "Uno", 2020);
// Console.WriteLine($"{carro1.Marca} {carro1.Modelo} - {carro1.Ano}");
// Console.WriteLine("\n--- Tentando criar carro com ano 1700 ---");
// Carro carro2 = new Carro("VW", "Fusca", 1700);
// Console.WriteLine($"O ano do {carro2.Modelo} ficou: {carro2.Ano}");


//6
// Pessoa p = new Pessoa();
// bool maiorIdade = p.SetIdade(20);
// Console.WriteLine("Idade: " + p.GetIdade());
// Console.WriteLine("Maior de idade? " + maiorIdade);


//7
// Retangulo r = new Retangulo();
// r.SetBase(10);
// r.SetAltura(5);
// Console.WriteLine("Base: " + r.GetBase());
// Console.WriteLine("Altura: " + r.GetAltura());
// Console.WriteLine("Área: " + r.CalcularArea());


//8
// Funcionario f = new Funcionario();
// f.SetNome("João");
// f.SetSalario(3000);
// f.SetSalario(3500); 
// f.SetSalario(2500);
// Console.WriteLine("Nome: " + f.GetNome());
// Console.WriteLine("Salário: R$ " + f.GetSalario());


//9
// Circulo c = new Circulo();
// c.SetRaio(5);
// Console.WriteLine("Raio: " + c.GetRaio());
// Console.WriteLine("Diâmetro: " + c.GetDiametro());
// Console.WriteLine("Área: " + c.GetArea());


//10
// Data data = new Data();
// data.SetMes(2);
// data.SetAno(2024); // ano bissexto
// data.SetDia(29);
// Console.WriteLine(data.GetDia() + "/" + data.GetMes() + "/" + data.GetAno());


//11
// Voo voo = new Voo();
// voo.SetNumeroVoo(1234);
// voo.SetOrigem("Porto Alegre");
// voo.SetDestino("São Paulo");
// Console.WriteLine("Voo: " + voo.GetNumeroVoo());
// Console.WriteLine("Origem: " + voo.GetOrigem());
// Console.WriteLine("Destino: " + voo.GetDestino());


//12
// Paciente p = new Paciente();
// p.SetNome("Maria");
// p.SetPeso(65.5);
// Console.WriteLine("Nome: " + p.GetNome());
// Console.WriteLine("Peso: " + p.GetPeso() + " kg");


//13
// Triangulo t = new Triangulo();
// t.SetLados(3, 4, 5);
// Console.WriteLine("Lado A: " + t.GetLadoA());
// Console.WriteLine("Lado B: " + t.GetLadoB());
// Console.WriteLine("Lado C: " + t.GetLadoC());


//14
// Imovel i = new Imovel();
// i.SetEndereco("Rua das Flores, 123");
// i.SetValor(200000);
// Console.WriteLine("Endereço: " + i.GetEndereco());
// Console.WriteLine("Valor antes do desconto: R$ " + i.GetValor());
// i.AplicarDesconto(10);
// Console.WriteLine("Valor após o desconto: R$ " + i.GetValor());


//15
// Contato c = new Contato();
// c.SetNome("Maria");
// c.SetTelefone("99999-9999");
// Agenda agenda = new Agenda();
// agenda.SetContato(c);
// Console.WriteLine("Nome: " + agenda.GetContato().GetNome());
// Console.WriteLine("Telefone: " + agenda.GetContato().GetTelefone());


//16
Empresa empresa = new Empresa();
empresa.SetNome("Minha Empresa");

Colaborador c1 = new Colaborador();
c1.SetNome("João");
c1.SetSalario(2500);

Colaborador c2 = new Colaborador();
c2.SetNome("Maria");
c2.SetSalario(3500);

empresa.AdicionarColaborador(c1);
empresa.AdicionarColaborador(c2);

Console.WriteLine("Empresa: " + empresa.GetNome());
Console.WriteLine("Folha de pagamento: R$ " + empresa.GetFolhaPagamento());