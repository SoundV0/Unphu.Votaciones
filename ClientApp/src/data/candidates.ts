import { Career } from '../types/voting';

// Generar planchas para cada carrera
const generatePlanchasForCareer = (careerName: string): any[] => {
    const photos = [
        'https://images.unsplash.com/photo-1600178572204-6ac8886aae63?crop=entropy&cs=tinysrgb&fit=max&fm=jpg&ixid=M3w3Nzg4Nzd8MHwxfHNlYXJjaHwxfHxwcm9mZXNzaW9uYWwlMjBzdHVkZW50JTIwcG9ydHJhaXR8ZW58MXx8fHwxNzYyMjUwMzY1fDA&ixlib=rb-4.1.0&q=80&w=1080',
        'https://images.unsplash.com/photo-1573496359142-b8d87734a5a2?crop=entropy&cs=tinysrgb&fit=max&fm=jpg&ixid=M3w3Nzg4Nzd8MHwxfHNlYXJjaHwxfHx5b3VuZyUyMHByb2Zlc3Npb25hbCUyMHdvbWFufGVufDF8fHx8MTc2MjI4MjA5OXww&ixlib=rb-4.1.0&q=80&w=1080',
        'https://images.unsplash.com/photo-1729697967428-5b98d11486a5?crop=entropy&cs=tinysrgb&fit=max&fm=jpg&ixid=M3w3Nzg4Nzd8MHwxfHNlYXJjaHwxfHxjb2xsZWdlJTIwc3R1ZGVudCUyMG1hbGV8ZW58MXx8fHwxNzYyMzcyNzI1fDA&ixlib=rb-4.1.0&q=80&w=1080',
        'https://images.unsplash.com/photo-1612115958726-9af4b6bd28d1?crop=entropy&cs=tinysrgb&fit=max&fm=jpg&ixid=M3w3Nzg4Nzd8MHwxfHNlYXJjaHwxfHxidXNpbmVzcyUyMHN0dWRlbnQlMjBwb3J0cmFpdHxlbnwxfHx8fDE3NjIzNTY5OTJ8MA&ixlib=rb-4.1.0&q=80&w=1080',
        'https://images.unsplash.com/photo-1757876506562-0b0087ab3dcd?crop=entropy&cs=tinysrgb&fit=max&fm=jpg&ixid=M3w3Nzg4Nzd8MHwxfHNlYXJjaHwxfHx1bml2ZXJzaXR5JTIwc3R1ZGVudCUyMGZlbWFsZXxlbnwxfHx8fDE3NjIzNzI3MjV8MA&ixlib=rb-4.1.0&q=80&w=1080',
        'https://images.unsplash.com/photo-1698795635777-09ddc4efbecd?crop=entropy&cs=tinysrgb&fit=max&fm=jpg&ixid=M3w3Nzg4Nzd8MHwxfHNlYXJjaHwxfHxtZWRpY2FsJTIwc3R1ZGVudCUyMHBvcnRyYWl0fGVufDF8fHx8MTc2MjM3MzEyNHww&ixlib=rb-4.1.0&q=80&w=1080',
        'https://images.unsplash.com/photo-1758685848521-ff7e4d136384?crop=entropy&cs=tinysrgb&fit=max&fm=jpg&ixid=M3w3Nzg4Nzd8MHwxfHNlYXJjaHwxfHxlbmdpbmVlcmluZyUyMHN0dWRlbnQlMjBwb3J0cmFpdHxlbnwxfHx8fDE3NjIzNzMxMjV8MA&ixlib=rb-4.1.0&q=80&w=1080',
        'https://images.unsplash.com/photo-1726722064997-d8d55362c663?crop=entropy&cs=tinysrgb&fit=max&fm=jpg&ixid=M3w3Nzg4Nzd8MHwxfHNlYXJjaHwxfHxmZW1hbGUlMjBzdHVkZW50JTIwcG9ydHJhaXQlMjBwcm9mZXNzaW9uYWx8ZW58MXx8fHwxNzYyMzcyNDg5fDA&ixlib=rb-4.1.0&q=80&w=1080'
    ];

    const firstNames = ['María', 'Carlos', 'Ana', 'Luis', 'Sofía', 'Diego', 'Carmen', 'Jorge', 'Isabella', 'Andrés', 'Valentina', 'Fernando', 'Daniela', 'Roberto', 'Patricia', 'Miguel', 'Gabriela', 'Ricardo', 'Laura', 'Javier'];
    const lastNames = ['Rodríguez', 'Martínez', 'Pérez', 'Hernández', 'González', 'Ramírez', 'Díaz', 'Vargas', 'Torres', 'López', 'Cruz', 'Acosta', 'Morales', 'Jiménez', 'Núñez', 'Santos', 'Fernández', 'Castillo', 'Medina', 'Ramos'];

    const planchas = [
        {
            id: `${careerName.toLowerCase().replace(/\s+/g, '-')}-plancha-1`,
            number: 1,
            name: 'Unidad Estudiantil',
            slogan: 'Juntos construimos el cambio',
            color: '#16a34a',
            proposals: [
                'Implementar espacios de estudio 24/7',
                'Programa de becas para estudiantes destacados',
                'Mejorar las instalaciones de la carrera',
                'Crear grupos de estudio colaborativos',
                'Organizar charlas con profesionales del área',
                'Fortalecer vínculos con empresas del sector',
                'Transparencia en todas las gestiones'
            ]
        },
        {
            id: `${careerName.toLowerCase().replace(/\s+/g, '-')}-plancha-2`,
            number: 2,
            name: 'Futuro ' + careerName,
            slogan: 'Innovación y compromiso estudiantil',
            color: '#2563eb',
            proposals: [
                'Digitalizar procesos administrativos',
                'Crear fondo de apoyo para estudiantes',
                'Ampliar programas de práctica profesional',
                'Servicios de tutoría académica gratuita',
                'Mejorar equipamiento de laboratorios',
                'Organizar eventos y conferencias',
                'Establecer convenios internacionales'
            ]
        },
        {
            id: `${careerName.toLowerCase().replace(/\s+/g, '-')}-plancha-3`,
            number: 3,
            name: 'Voz Estudiantil',
            slogan: 'Tu voz, nuestro compromiso',
            color: '#dc2626',
            proposals: [
                'Sistema de evaluación docente transparente',
                'Flexibilizar horarios de clases',
                'Crear biblioteca especializada',
                'Implementar tecnología de punta',
                'Torneos deportivos intercarreras',
                'Programa de voluntariado social',
                'Mejorar comunicación estudiante-autoridades'
            ]
        }
    ];

    return planchas.map(plancha => ({
        ...plancha,
        members: [
            {
                position: 'Presidente/a',
                name: `${firstNames[Math.floor(Math.random() * firstNames.length)]} ${lastNames[Math.floor(Math.random() * lastNames.length)]}`,
                photo: photos[Math.floor(Math.random() * photos.length)],
                year: '4to año'
            },
            {
                position: 'Vicepresidente/a',
                name: `${firstNames[Math.floor(Math.random() * firstNames.length)]} ${lastNames[Math.floor(Math.random() * lastNames.length)]}`,
                photo: photos[Math.floor(Math.random() * photos.length)],
                year: '3er año'
            },
            {
                position: 'Secretario/a',
                name: `${firstNames[Math.floor(Math.random() * firstNames.length)]} ${lastNames[Math.floor(Math.random() * lastNames.length)]}`,
                photo: photos[Math.floor(Math.random() * photos.length)],
                year: '3er año'
            },
            {
                position: 'Representante área de proyectos',
                name: `${firstNames[Math.floor(Math.random() * firstNames.length)]} ${lastNames[Math.floor(Math.random() * lastNames.length)]}`,
                photo: photos[Math.floor(Math.random() * photos.length)],
                year: '4to año'
            },
            {
                position: 'Coordinación de eventos y comunicación',
                name: `${firstNames[Math.floor(Math.random() * firstNames.length)]} ${lastNames[Math.floor(Math.random() * lastNames.length)]}`,
                photo: photos[Math.floor(Math.random() * photos.length)],
                year: '2do año'
            },
            {
                position: 'Vocal 1',
                name: `${firstNames[Math.floor(Math.random() * firstNames.length)]} ${lastNames[Math.floor(Math.random() * lastNames.length)]}`,
                photo: photos[Math.floor(Math.random() * photos.length)],
                year: '3er año'
            },
            {
                position: 'Vocal 2',
                name: `${firstNames[Math.floor(Math.random() * firstNames.length)]} ${lastNames[Math.floor(Math.random() * lastNames.length)]}`,
                photo: photos[Math.floor(Math.random() * photos.length)],
                year: '2do año'
            },
            {
                position: 'Vocal 3',
                name: `${firstNames[Math.floor(Math.random() * firstNames.length)]} ${lastNames[Math.floor(Math.random() * lastNames.length)]}`,
                photo: photos[Math.floor(Math.random() * photos.length)],
                year: '3er año'
            }
        ]
    }));
};

export const careers: Career[] = [
    {
        id: 'arquitectura',
        name: 'Arquitectura',
        icon: '🏛️',
        bannerImage: '/banners/arquitectura.jpg',
        planchas: generatePlanchasForCareer('Arquitectura')
    },
    {
        id: 'medicina',
        name: 'Medicina',
        icon: '⚕️',
        bannerImage: '/banners/medicina.jpg',
        planchas: generatePlanchasForCareer('Medicina')
    },
    {
        id: 'farmacia',
        name: 'Farmacia',
        icon: '💊',
        bannerImage: '/banners/farmacia.jpg',
        planchas: generatePlanchasForCareer('Farmacia')
    },
    {
        id: 'odontologia',
        name: 'Odontología',
        icon: '🦷',
        bannerImage: '/banners/odontologia.jpg',
        planchas: generatePlanchasForCareer('Odontología')
    },
    {
        id: 'informatica',
        name: 'Ing. en Sistemas',           // 👈 cambiado
        icon: '💻',
        bannerImage: '/banners/ing-sistemas.jpg', // 👈 banner para sistemas
        planchas: generatePlanchasForCareer('Ing. en Sistemas')
    },
    {
        id: 'ingenieria-civil',
        name: 'Ingeniería Civil',
        icon: '🏗️',
        bannerImage: '/banners/ingenieria-civil.jpg',
        planchas: generatePlanchasForCareer('Ingeniería Civil')
    },
    {
        id: 'ingenieria-industrial',
        name: 'Ingeniería Industrial',
        icon: '⚙️',
        bannerImage: '/banners/ingenieria-industrial.jpg',
        planchas: generatePlanchasForCareer('Ingeniería Industrial')
    },
    {
        id: 'derecho',
        name: 'Derecho',
        icon: '⚖️',
        bannerImage: '/banners/derecho.jpg',
        planchas: generatePlanchasForCareer('Derecho')
    },
    {
        id: 'psicologia',
        name: 'Psicología',
        icon: '🧠',
        bannerImage: '/banners/psicologia.jpg',
        planchas: generatePlanchasForCareer('Psicología')
    },
    {
        id: 'educacion',
        name: 'Educación',
        icon: '📚',
        bannerImage: '/banners/educacion.jpg',
        planchas: generatePlanchasForCareer('Educación')
    },
    {
        id: 'ciencias-economicas',
        name: 'Ciencias Económicas y Sociales',
        icon: '📊',
        bannerImage: '/banners/ciencias-economicas.jpg',
        planchas: generatePlanchasForCareer('Ciencias Económicas y Sociales')
    }
];
