# jsongen

Ferramenta CLI para gerar estruturas de JSON com campos e tipos definidos via linha de comando. Uma ferramenta pessoal para me ajudar com Seed Data

## Uso
```bash
jsongen -f <nome;tipo> [options]
```

## Opções

| Flag | Descrição | Padrão |
|------|-----------|--------|
| `-f`, `--field` | Define um campo no formato `nome;tipo` | obrigatório |
| `-o`, `--output` | Caminho de saída do arquivo `.json` | `./output.json` |
| `-c`, `--count` | Quantidade de repetições do objeto | `10` |

## Tipos suportados

| Tipo | Descrição |
|------|-----------|
| `string` | Texto vazio |
| `int` / `number` | Número inteiro `0` |
| `double` | Número decimal `0.0` |
| `bool` | Booleano `false` |
| `guid` | UUID gerado automaticamente |
| `null` | Valor nulo |

## Exemplo
```bash
jsongen \
  -f "id;guid" \
  -f "name;string" \
  -f "password;string" \
  -c 50 \
  -o ./muscle_groups.json
```