import Pyro5.api

proxy = Pyro5.api.Proxy("PYRONAME:Abc.Bolinhas")

print('\n<<<<< teste função validaCPF() >>>>>>>>>')
cpf = input("Digite um CPF para validar (com ou sem pontuação): ").strip()
valido = proxy.validaCPF(cpf)
print("CPF válido!" if valido else "CPF inválido!")
