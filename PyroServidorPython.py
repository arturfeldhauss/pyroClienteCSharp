import Pyro5.api, random, os, base64

@Pyro5.api.expose
class AbcBolhinhas():

    def getNumeroSorte(self):
        return random.randint(0, 1000)

    def getSoma(self, a, b):
        return (int(a)+int(b))

    def listarDiretorio(self, dir):
        return os.listdir(dir)

    def salvarArquivo(self, arqEmBase64, nomeArquivo):
        with open('new_' + nomeArquivo, "wb") as file:
            file.write(base64.decodebytes(arqEmBase64.encode('utf-8')))
        return True

    def validaCPF(self, cpf):
        digitos = ''.join(c for c in str(cpf) if c.isdigit())
        return len(digitos) == 11

daemon = Pyro5.api.Daemon()
nameserver = Pyro5.api.locate_ns()
obj = AbcBolhinhas()
uri = daemon.register(obj)
nameserver.register("Abc.Bolinhas", uri)
daemon.requestLoop()
