"""Gera o ícone do aplicativo (caminhão branco sobre quadrado azul arredondado).

Uso: python gerar_icone.py <saida.ico>
Sem dependências externas: desenha com supersampling e grava PNGs dentro do .ico.
"""
import math
import struct
import sys
import zlib

AZUL = (31, 95, 175)
BRANCO = (255, 255, 255)
ESCURO = (30, 36, 48)


def dentro_retangulo_arredondado(x, y, x0, y0, x1, y1, r):
    if x < x0 or x > x1 or y < y0 or y > y1:
        return False
    cx = min(max(x, x0 + r), x1 - r)
    cy = min(max(y, y0 + r), y1 - r)
    return (x - cx) ** 2 + (y - cy) ** 2 <= r * r


def cor_no_ponto(x, y):
    """Coordenadas normalizadas 0..1. Retorna (r,g,b,a) ou None."""
    if not dentro_retangulo_arredondado(x, y, 0.03, 0.03, 0.97, 0.97, 0.18):
        return None
    # rodas
    for cx in (0.30, 0.70):
        d = math.hypot(x - cx, y - 0.72)
        if d <= 0.085:
            return BRANCO if d <= 0.035 else ESCURO
    # baú
    if dentro_retangulo_arredondado(x, y, 0.14, 0.28, 0.60, 0.68, 0.03):
        return BRANCO
    # cabine
    if dentro_retangulo_arredondado(x, y, 0.63, 0.40, 0.86, 0.68, 0.04):
        if dentro_retangulo_arredondado(x, y, 0.67, 0.44, 0.80, 0.53, 0.02):
            return AZUL  # janela
        return BRANCO
    return AZUL


def desenhar(tamanho, amostras=4):
    linhas = []
    for py in range(tamanho):
        linha = bytearray([0])
        for px in range(tamanho):
            soma = [0, 0, 0, 0]
            for sy in range(amostras):
                for sx in range(amostras):
                    x = (px + (sx + 0.5) / amostras) / tamanho
                    y = (py + (sy + 0.5) / amostras) / tamanho
                    c = cor_no_ponto(x, y)
                    if c:
                        soma[0] += c[0]; soma[1] += c[1]; soma[2] += c[2]; soma[3] += 255
            n = amostras * amostras
            a = soma[3] / n
            if a == 0:
                linha += bytes([0, 0, 0, 0])
            else:
                cobertura = soma[3] / 255
                linha += bytes([int(soma[0] / cobertura), int(soma[1] / cobertura), int(soma[2] / cobertura), int(a)])
        linhas.append(bytes(linha))
    return b"".join(linhas)


def png(tamanho, dados):
    def bloco(tipo, conteudo):
        return struct.pack(">I", len(conteudo)) + tipo + conteudo + struct.pack(">I", zlib.crc32(tipo + conteudo) & 0xFFFFFFFF)
    cabecalho = struct.pack(">IIBBBBB", tamanho, tamanho, 8, 6, 0, 0, 0)
    return b"\x89PNG\r\n\x1a\n" + bloco(b"IHDR", cabecalho) + bloco(b"IDAT", zlib.compress(dados, 9)) + bloco(b"IEND", b"")


def main(saida):
    tamanhos = [16, 24, 32, 48, 64, 256]
    imagens = [png(t, desenhar(t)) for t in tamanhos]
    cab = struct.pack("<HHH", 0, 1, len(imagens))
    deslocamento = 6 + 16 * len(imagens)
    entradas = b""
    for t, img in zip(tamanhos, imagens):
        lado = 0 if t == 256 else t
        entradas += struct.pack("<BBBBHHII", lado, lado, 0, 0, 1, 32, len(img), deslocamento)
        deslocamento += len(img)
    with open(saida, "wb") as f:
        f.write(cab + entradas + b"".join(imagens))


if __name__ == "__main__":
    main(sys.argv[1])
