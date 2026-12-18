# Mirror bidireccional GitHub <-> GitLab

El repositorio se sincroniza en dos direcciones mediante GitHub Actions:

- **GitHub → GitLab**: en cada push directo a `main`.
- **GitLab → GitHub**: cada 15 minutos y mediante `workflow_dispatch`.
- Protección contra bucles: las fusiones desde GitLab usan el marcador `[mirror-sync]`, por lo que el push resultante no se replica de vuelta de inmediato. Las ejecuciones programadas convergen ambas ramas `main`.

## Configuración necesaria

1. En GitHub, añade el secreto de repositorio `GL_PAT`: un Personal Access Token de GitLab con ámbito `write_repository` para el usuario `BENDER_5000`.
2. El workflow usa `GITHUB_TOKEN` (permisos `contents: write`) para hacer push en GitHub.
3. La URL de GitLab está configurada en `env.GL_REPO` dentro de `.github/workflows/mirror.yml`.

## Prueba del mirror

### GitHub → GitLab
```bash
echo "# prueba $(date +%s)" >> MIRROR_TEST.md
git add MIRROR_TEST.md && git commit -m "Test mirror GitHub to GitLab"
git push origin main
# Comprobar en GitLab que el commit aparece en main.
```

### GitLab → GitHub
```bash
# Hacer un commit directamente en GitLab (por API o clonando con token)
curl -sS -X POST \
  -H "PRIVATE-TOKEN: $GL_PAT" \
  -H "Content-Type: application/json" \
  "https://gitlab.com/api/v4/projects/BENDER_5000%2Fcuenta-digital-madrid/repository/commits" \
  -d '{"branch":"main","commit_message":"Test mirror GitLab to GitHub","actions":[{"action":"create","file_path":"MIRROR_TEST_GL.md","content":"prueba\n"}]}'

# Disparar el workflow manualmente y esperar a que el commit aparezca en GitHub main.
gh workflow run mirror.yml
```

En caso de conflicto, el workflow falla y hay que resolverlo manualmente en GitHub; después, una ejecución programada convergerá ambos lados.
