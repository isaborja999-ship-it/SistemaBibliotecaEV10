# Guía de Git y GitHub desde cero (Git Flow explicado fácil)

## 0. La idea de Git Flow en 30 segundos

Imagina tu proyecto como un libro:

| Rama | Para qué sirve |
|------|----------------|
| `main` | El libro **terminado**. Solo recibe versiones finales (la release). |
| `develop` | El **borrador** donde se junta todo lo que ya funciona. |
| `feature/algo` | Una **hoja de trabajo** para una tarea. Se crea desde `develop`, se termina y se une de vuelta a `develop` con un Pull Request (PR). |
| `release/1.1.0` | El **cierre**: se crea desde `develop` al final y se une a `main`. |

El ciclo de CADA tarea siempre es el mismo (7 pasos):

1. `git checkout develop` y `git pull origin develop` (traer lo último)
2. `git checkout -b feature/nombre` (crear tu rama de trabajo)
3. Copiar los archivos de esa tarea
4. `dotnet build` (verificar que compila)
5. `git add` + `git commit` (guardar con un mensaje)
6. `git push -u origin feature/nombre` (subirla a GitHub)
7. En GitHub: Pull Request hacia `develop` → Merge

## 1. Preparación (una sola vez)

1. Instala Git: https://git-scm.com/downloads (en Windows trae **Git Bash**).
2. Crea cuenta en https://github.com si no la tienes.
3. Abre **Git Bash** (o la terminal de VS Code y elige Git Bash). Usa Git Bash para TODOS los comandos de esta guía.
4. Configura tu identidad:

```bash
git config --global user.name "Tu Nombre"
git config --global user.email "tu_correo@ejemplo.com"
git config --global init.defaultBranch main
```

5. Descomprime `SistemaBiblioteca.zip` y **renombra** la carpeta a `SistemaBiblioteca_COMPLETO`.
   Es tu "almacén": de ahí copiarás los archivos poco a poco. **No es el repositorio.**
6. Ubícate en la carpeta que contiene `SistemaBiblioteca_COMPLETO`:

```bash
cd "/ruta/donde/descomprimiste"      # ejemplo en Windows: cd /c/Users/TuUsuario/Documents
ls                                   # debes ver SistemaBiblioteca_COMPLETO
```

## 2. Crear el repositorio nuevo en GitHub

1. En GitHub: botón **+** → **New repository**.
2. Nombre: `sistema-biblioteca`. Déjalo **Public** (o Private si tu instructor te lo permite).
3. **NO marques** "Add a README", ".gitignore" ni "license". Debe quedar vacío.
4. Clic en **Create repository** y copia la URL: `https://github.com/TU_USUARIO/sistema-biblioteca.git`

## 3. Crear el repositorio local con `main` y `develop`

```bash
mkdir SistemaBiblioteca
cd SistemaBiblioteca
git init -b main

cp ../SistemaBiblioteca_COMPLETO/.gitignore .
echo "# Sistema de Biblioteca" > README.md

git add .gitignore README.md
git commit -m "chore: commit inicial con README y .gitignore"

git remote add origin https://github.com/TU_USUARIO/sistema-biblioteca.git
git push -u origin main
```

(La primera vez Git abrirá el navegador para que inicies sesión en GitHub. Acepta.)

Ahora crea `develop`:

```bash
git checkout -b develop
git push -u origin develop
```

**Muy recomendado:** en GitHub ve a **Settings → Branches → Default branch**, cámbiala a `develop` y guarda.
Así los Pull Requests apuntan a `develop` por defecto.

---

## 4. Las tareas (ramas feature)

> Todas estas ramas se hacen desde la carpeta `SistemaBiblioteca` (el repositorio).
> Después de cada merge en GitHub, repite el bloque "Después del merge".

### Rama 1: `feature/sqlite-setup`

```bash
git checkout develop
git pull origin develop
git checkout -b feature/sqlite-setup

dotnet --version
dotnet new console --name SistemaBiblioteca --output . --framework net10.0
dotnet package add Microsoft.Data.Sqlite --version "10.0.*"
dotnet build

git add SistemaBiblioteca.csproj Program.cs
git commit -m "chore: crear proyecto de consola y agregar paquete Microsoft.Data.Sqlite"

mkdir -p Data Exceptions
cp ../SistemaBiblioteca_COMPLETO/Data/Database.cs Data/
dotnet build
git add Data/Database.cs
git commit -m "feat: agregar clase Database con cadena de conexión y método GetConnection"

cp ../SistemaBiblioteca_COMPLETO/Exceptions/BibliotecaException.cs Exceptions/
cp ../SistemaBiblioteca_COMPLETO/Data/ErroresSqlite.cs Data/
dotnet build
git add Exceptions Data/ErroresSqlite.cs
git commit -m "feat: agregar excepciones personalizadas y traductor de errores de SQLite"

git push -u origin feature/sqlite-setup
```

**En GitHub:** aparece un botón verde **Compare & pull request** → verifica que diga
`base: develop` ← `compare: feature/sqlite-setup` → **Create pull request** → **Merge pull request** → **Confirm merge**
(opcional: **Delete branch**).

**Después del merge (en la terminal):**

```bash
git checkout develop
git pull origin develop
```

### Rama 2: `feature/database-schema`

```bash
git checkout -b feature/database-schema

cp ../SistemaBiblioteca_COMPLETO/Data/Database.Esquema.cs Data/
dotnet build
git add Data/Database.Esquema.cs
git commit -m "feat: crear esquema STRICT de libros, usuarios y prestamos con claves y restricciones"

git push -u origin feature/database-schema
```

Pull Request → Merge → luego `git checkout develop` y `git pull origin develop`.

### Rama 3: `feature/libro-repository`

```bash
git checkout -b feature/libro-repository

mkdir -p Models Repositories
cp ../SistemaBiblioteca_COMPLETO/Models/Libro.cs Models/
dotnet build
git add Models/Libro.cs
git commit -m "feat: agregar modelo Libro"

cp ../SistemaBiblioteca_COMPLETO/Repositories/ILibroRepository.cs Repositories/
dotnet build
git add Repositories/ILibroRepository.cs
git commit -m "feat: definir interfaz ILibroRepository"

cp ../SistemaBiblioteca_COMPLETO/Repositories/LibroRepository.cs Repositories/
dotnet build
git add Repositories/LibroRepository.cs
git commit -m "feat: implementar LibroRepository con consultas parametrizadas"

git push -u origin feature/libro-repository
```

Pull Request → Merge → luego `git checkout develop` y `git pull origin develop`.

### Rama 4: `feature/usuario-repository`

```bash
git checkout -b feature/usuario-repository

cp ../SistemaBiblioteca_COMPLETO/Models/Usuario.cs Models/
dotnet build
git add Models/Usuario.cs
git commit -m "feat: agregar modelo Usuario"

cp ../SistemaBiblioteca_COMPLETO/Repositories/IUsuarioRepository.cs Repositories/
cp ../SistemaBiblioteca_COMPLETO/Repositories/UsuarioRepository.cs Repositories/
dotnet build
git add Repositories/IUsuarioRepository.cs Repositories/UsuarioRepository.cs
git commit -m "feat: implementar UsuarioRepository con consultas parametrizadas"

git push -u origin feature/usuario-repository
```

Pull Request → Merge → luego `git checkout develop` y `git pull origin develop`.

### Rama 5: `feature/prestamo-repository`

```bash
git checkout -b feature/prestamo-repository

cp ../SistemaBiblioteca_COMPLETO/Models/EstadoPrestamo.cs Models/
cp ../SistemaBiblioteca_COMPLETO/Models/Prestamo.cs Models/
dotnet build
git add Models/EstadoPrestamo.cs Models/Prestamo.cs
git commit -m "feat: agregar modelo Prestamo y enum EstadoPrestamo"

cp ../SistemaBiblioteca_COMPLETO/Data/FormatoFecha.cs Data/
dotnet build
git add Data/FormatoFecha.cs
git commit -m "feat: agregar conversión de fechas a formato ISO 8601"

cp ../SistemaBiblioteca_COMPLETO/Repositories/IPrestamoRepository.cs Repositories/
cp ../SistemaBiblioteca_COMPLETO/Repositories/PrestamoRepository.cs Repositories/
dotnet build
git add Repositories/IPrestamoRepository.cs Repositories/PrestamoRepository.cs
git commit -m "feat: implementar PrestamoRepository con CRUD y conteos"

git push -u origin feature/prestamo-repository
```

Pull Request → Merge → luego `git checkout develop` y `git pull origin develop`.

### Rama 6: `feature/services-refactor`

```bash
git checkout -b feature/services-refactor

mkdir -p Services
cp ../SistemaBiblioteca_COMPLETO/Services/LibroService.cs Services/
dotnet build
git add Services/LibroService.cs
git commit -m "refactor: LibroService usa ILibroRepository en lugar de List<T>"

cp ../SistemaBiblioteca_COMPLETO/Services/UsuarioService.cs Services/
dotnet build
git add Services/UsuarioService.cs
git commit -m "refactor: UsuarioService usa IUsuarioRepository en lugar de List<T>"

git push -u origin feature/services-refactor
```

Pull Request → Merge → luego `git checkout develop` y `git pull origin develop`.

### Rama 7: `feature/prestamo-transactions`

```bash
git checkout -b feature/prestamo-transactions

cp ../SistemaBiblioteca_COMPLETO/Repositories/IPrestamoTransacciones.cs Repositories/
cp ../SistemaBiblioteca_COMPLETO/Repositories/PrestamoRepository.Transacciones.cs Repositories/
dotnet build
git add Repositories/IPrestamoTransacciones.cs Repositories/PrestamoRepository.Transacciones.cs
git commit -m "feat: registrar préstamo y devolución dentro de una transacción"

cp ../SistemaBiblioteca_COMPLETO/Services/PrestamoService.cs Services/
dotnet build
git add Services/PrestamoService.cs
git commit -m "feat: PrestamoService con reglas de negocio y transacciones"

cp ../SistemaBiblioteca_COMPLETO/Program.cs .
dotnet build
git add Program.cs
git commit -m "feat: integrar Database, repositorios y servicios en el menú de consola"

git push -u origin feature/prestamo-transactions
```

Pull Request → Merge → luego `git checkout develop` y `git pull origin develop`.

**Aquí el proyecto ya está completo. Pruébalo:** `dotnet run`.

### Rama 8 (opcional): `feature/documentacion`

```bash
git checkout -b feature/documentacion

mkdir -p docs
cp ../SistemaBiblioteca_COMPLETO/README.md .
cp ../SistemaBiblioteca_COMPLETO/docs/*.md docs/
git add README.md docs
git commit -m "docs: agregar README, guía de Git, guion del video y lista de evidencias"

git push -u origin feature/documentacion
```

Pull Request → Merge → luego `git checkout develop` y `git pull origin develop`.

---

## 5. Cierre: release 1.1.0 y etiqueta

```bash
# 1. Crear la release desde develop
git checkout develop
git pull origin develop
git checkout -b release/1.1.0
git push -u origin release/1.1.0

# 2. Integrar en main y poner la etiqueta
git checkout main
git pull origin main
git merge --no-ff release/1.1.0 -m "release: versión 1.1.0 con persistencia en SQLite"
git tag -a v1.1.0 -m "Versión 1.1.0: persistencia con SQLite y patrón repositorio"

# 3. Integrar también en develop
git checkout develop
git merge --no-ff release/1.1.0 -m "merge: integrar release 1.1.0 en develop"

# 4. Subir todo
git push origin main
git push origin develop
git push origin v1.1.0

# 5. Borrar la rama de release (ya cumplió su función)
git branch -d release/1.1.0
git push origin --delete release/1.1.0
```

## 6. Verificación final (tómale capturas)

```bash
git log --oneline --graph --all
git tag
git status
```

En GitHub revisa: pestaña **Pull requests → Closed** (deben aparecer los 7–8 PRs) y **Releases/Tags** (debe verse `v1.1.0`).

## 7. Problemas frecuentes

| Problema | Solución |
|----------|----------|
| `Permission denied` o pide contraseña y falla | GitHub ya no acepta contraseña: usa el inicio de sesión del navegador, o un *Personal Access Token* (Settings → Developer settings → Tokens). |
| `fatal: not a git repository` | Estás en la carpeta equivocada. Haz `cd` a `SistemaBiblioteca` (el repositorio). |
| `cp: cannot stat ...` | La ruta `../SistemaBiblioteca_COMPLETO` no existe. Revisa que ambas carpetas estén una al lado de la otra. |
| `git push` rechazado ("non-fast-forward") | Haz `git pull origin NOMBRE_DE_LA_RAMA` y vuelve a intentar. |
| El PR no dice `base: develop` | En la página del PR, cambia el desplegable **base** a `develop` antes de crearlo. |
| Subí por error `bin/`, `obj/` o `.db` | Revisa que `.gitignore` esté en el primer commit. Si ya se subieron: `git rm -r --cached bin obj` y haz commit. |
| Olvidé hacer `git pull` en `develop` y mi rama quedó desactualizada | `git checkout develop`, `git pull origin develop`, y crea la rama de nuevo. |
