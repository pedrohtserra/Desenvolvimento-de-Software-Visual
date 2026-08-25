int[] vetor = new int[100];

for (int i = 0; i < 100; i++){
    vetor[i] = new Random().Next(100);
}

for (int i = 0; i < 100; i++){
    Console.Write($"{vetor[i]} ");
}

Console.Write("\n\n");

for (int i = 0; i < 100 - 1; i++){
    for (int j = 0; j < 100 - i - 1; j++){
        if (vetor[j] > vetor[j + 1]){
            int aux = vetor[j + 1];
            vetor[j + 1] = vetor[j];
            vetor[j] = aux;
        }
    }
}

for (int i = 0; i < 100; i++){
    Console.Write($"{vetor[i]} ");
}

Console.Write("\n\n");

int[] vetor2 = new int[100];

for (int i = 0; i < 100; i++){
    vetor2[i] = new Random().Next(100);
}

for (int i = 0; i < 100; i++){
    Console.Write($"{vetor2[i]} ");
}

Console.Write("\n\n");

Array.Sort(vetor2);

for (int i = 0; i < 100; i++){
    Console.Write($"{vetor2[i]} ");
}