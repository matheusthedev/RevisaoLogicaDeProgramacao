// Variaveis
//C# - linguagem fortemente tipada
//tipos de dado: string, int, float, double, bool
//tipoDeDado nomeDaVariavel = valorAtribuido

// string nome = "Laura"; //Criando e atribuindo a variavel

// int idade = 18; //Criei e atribui a variavel

// Console.WriteLine("O nome do usuario e: " + nome);//Imprimi a variavel com CONCATENACAO


// Console.WriteLine(@$"A idade do usuario e: {idade}");//Imprimi a variavel

// var
// var nomeDois = "Matheus";
// varIdade = 18;
// varVerificacao = true;

//constantes
// const int qtdDeMeses = 12;
// Console.WriteLine(qtdDeMeses);


//Operadores aritmeticos
int anoAtual = 2025;
int anoNascimento = 2007;

int idade3 = anoAtual - anoNascimento;

Console.WriteLine(idade3);

float trocadoMae = 2.20f;
float trocadoVo = 150.60f;

float trocadoTotal = trocadoMae + trocadoVo;

Console.WriteLine("O trocado total foi de: R$" + trocadoTotal);

int numero01 = 6;
int numero02 = 2;

int multiplicacao = numero01 * numero02;
int divisao = numero01 / numero02;
int resto = numero01 % numero02;

Console.WriteLine($"O resultado da multiplicacao e: {multiplicacao}");
Console.WriteLine($"O resultado da divisao e: {divisao}");
Console.WriteLine($"O resultado do resto e: {resto}");

Console.WriteLine("--------------------------------------------");

//Operadores logicos

int idadeMatheus = 18;
bool suco = false;
bool roupaDeTime = false;

if(idadeMatheus >= 18 && !suco || !roupaDeTime){
    Console.WriteLine("Tuts tuts");
} else {
    Console.WriteLine("Proibido menores de idade e consumos");
}
Console.WriteLine("--------------------------------------------");

//Condicionais
// int dindinDoRyan = int.Parse(Console.ReadLine()!);
// int dindinDoSillas = int.Parse(Console.ReadLine()!);

// if(dindinDoRyan > dindinDoSillas){
//     Console.WriteLine("O Ryan paga a pizza hoje");
// } else if(dindinDoRyan > dindinDoSillas) {
//     Console.WriteLine("O Sillas paga a pizza hoje");
// } else{
//     Console.WriteLine("Vao ter que rachar a conta");
// }

Console.WriteLine("--------------------------------------------");
//Switch case
string diaDaSemana = "Terca-Feira";

switch (diaDaSemana)
{
    case "Domingo":
    Console.WriteLine("Domingou, hora do fantastico");
    break;
    case "Segunda":
    Console.WriteLine("Segundou, sono bravo");
    break;
    case "Terca-feira":
    Console.WriteLine("Tercou, dia de pizza em dobro");
    break;
    case "Quarta-feira":
    Console.WriteLine("Quarta, hora da feijuca");
    break;
    case "Quinta-feira":
    Console.WriteLine("Quinta, Nao aguento mais");
    break;
    case "Sexta-feira":
    Console.WriteLine("Sextou, hora do dia da maldade");
    break;
    case "Sabado":
    Console.WriteLine("Sabado, Faxina pipoca e chocolate");
    break;
    default:
    Console.WriteLine("ops esse dia no exist");
    break;
}


//Lacos
//for
for(int i =0; i <=  10; i++){
    Console.WriteLine(i);
}
Console.WriteLine("--------------------------------------------");

for(int i = 10; i >= 1; i--){
    Console.WriteLine(i);
}
//while
bool amarVoce = true;

while(amarVoce){
    Console.WriteLine("Te amo");
    amarVoce = false;
}
//do while
bool minerio = true;

do{
    Console.WriteLine("Minerando...");
} while(minerio);