Integrantes del grupo:
	
FERNANDEZ ARIAS KEMBLY STEFY
VILLAPLANA NAVARRO KENNETH
LEIVA SANCHEZ ALLAN ANDREY
TOKUC OSMAN EMRE

Repositorio Github:
	https://github.com/0smna/ProyectoMedico.git
	
	Aplicación de los Principios SOLID en el Proyecto "ProyectoMedico"
1. Single Responsibility Principle (SRP)
Este principio establece que una clase debe tener una única responsabilidad o razón para cambiar. 
En el proyecto ProyectoMedico, las funcionalidades se separan en diferentes servicios como:
 gestión de pacientes, consultas médicas, autenticación y conexión a base de datos.
 Por ejemplo: PacienteService para manejar pacientes, ConsultaService para consultas médicas
	y AuthService para la autenticación de usuarios.
	
2. Open/Closed Principle (OCP)
Este principio indica que el software debe estar abierto para extensión pero cerrado para modificación. 
En el proyecto médico, se pueden agregar nuevos tipos de usuarios o médicos sin modificar las clases existentes. 
Por ejemplo, la jerarquía de Usuario puede extenderse para incluir Médico General,
 Médico Especialista o Administrador sin alterar el código base.

3. Liskov Substitution Principle (LSP)
Este principio establece que las clases derivadas deben poder sustituir a su clase base sin afectar
 el comportamiento del sistema.
 En el proyecto, cualquier función que espere un objeto de tipo Usuario debería poder trabajar correctamente
 con instancias de Médico o Administrador.

4. Interface Segregation Principle (ISP)
Este principio recomienda dividir las interfaces grandes en interfaces más pequeñas y específicas.
 En el sistema médico, los médicos necesitan funcionalidades como ver pacientes o crear consultas,
 pero no administrar usuarios. 
Por ello, se pueden crear interfaces separadas como IVerPacientes, ICrearConsulta e IAdministrarUsuarios.

5. Dependency Inversion Principle (DIP)
Este principio establece que los módulos de alto nivel no deben depender de módulos de bajo nivel,
 sino de abstracciones.
 En el proyecto, la lógica de negocio no debería depender directamente de SQLlite, 
 sino de una interfaz de repositorio como IRepository.
 Esto permite cambiar la base de datos sin afectar el resto del sistema.

Entonces podes determinar que la aplicación de los principios SOLID en el proyecto ProyectoMedico 
mejora la organización del código, facilita el mantenimiento y permite escalar el sistema con mayor facilidad,
permitiendo que no se genere una deuda técnica a largo plazo.
Estos principios son fundamentales para desarrollar software robusto y profesional.

Los patrones de diseño:
	Se utiliza MVC para conseptualizar inserciones de registros, consultas de pacientes, actualizar informacion y 
	eliminar datos, caso aplicado con los DAO.
	
	Seguidamente tenemos las diferentes capas como: paciente, consulta y auth. 
		Esto brinda la ventaja de centralizar la lógica, reducir la duplicación de código y facilita el mantenimiento.
		
	Luego tenemos el patron de repositorio donde podemos ver el paciente y la consulta que facilita las pruebas
	unitarias y acopla la lógica del sistema con la base de datos.
	
	Otro factor importante es el de la inyección de dependencias como los servicios, repositorios y modelos.
