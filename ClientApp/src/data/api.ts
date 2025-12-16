// ClientApp/src/data/api.ts
import type { Plancha, Member } from "../types/voting";

// DTOs que vienen del backend (json de /api/planchas/carrera/{careerCode})
export interface MiembroPlanchaDto {
    cargoId: number;
    cargoNombre: string;
    matricula: string;
    nombreCompleto: string;
}

export interface PropuestaPlanchaDto {
    orden: number;
    titulo: string;
    descripcion: string;
}

export interface PlanchaDto {
    planchaId: number;
    numeroPlancha: number;
    nombrePlancha: string | null;
    colorHex: string | null;
    miembros: MiembroPlanchaDto[];
    propuestas: PropuestaPlanchaDto[];
}

// ———————————————————————————
// Helper para mapear DTO → interfaz Plancha del frontend
// ———————————————————————————

const fallbackColors = ["#16a34a", "#2563eb", "#dc2626"];

const memberPhotos = [
    "https://images.unsplash.com/photo-1600178572204-6ac8886aae63?auto=format&fit=crop&w=400&q=80",
    "https://images.unsplash.com/photo-1573496359142-b8d87734a5a2?auto=format&fit=crop&w=400&q=80",
    "https://images.unsplash.com/photo-1729697967428-5b98d11486a5?auto=format&fit=crop&w=400&q=80",
    "https://images.unsplash.com/photo-1612115958726-9af4b6bd28d1?auto=format&fit=crop&w=400&q=80",
];

const years = ["2do año", "3er año", "4to año"];

function randomFrom<T>(arr: T[]): T {
    return arr[Math.floor(Math.random() * arr.length)];
}

function mapPlanchaDtoToPlancha(dto: PlanchaDto, index: number): Plancha {
    const color =
        dto.colorHex && dto.colorHex.trim().length > 0
            ? dto.colorHex
            : fallbackColors[index % fallbackColors.length];

    const members: Member[] = dto.miembros.map((m) => ({
        position: m.cargoNombre,
        name: m.nombreCompleto,
        // por ahora usamos fotos y año de prueba
        photo: randomFrom(memberPhotos),
        year: randomFrom(years),
    }));

    const proposals = dto.propuestas
        .sort((a, b) => a.orden - b.orden)
        .map((p) => p.titulo || p.descripcion);

    return {
        id: dto.planchaId.toString(),
        number: dto.numeroPlancha,
        name: dto.nombrePlancha ?? `Plancha ${dto.numeroPlancha}`,
        slogan: proposals[0] ?? "Nuestro compromiso es contigo",
        color,
        proposals,
        members,
    };
}

// Cambia este baseUrl si tu backend corre en otro puerto
const baseUrl = "https://localhost:7005";

export async function fetchPlanchasByCareer(
    careerCode: string
): Promise<Plancha[]> {
    const resp = await fetch(
        `${baseUrl}/api/planchas/carrera/${encodeURIComponent(careerCode)}`,
        {
            credentials: "include",
        }
    );

    if (!resp.ok) {
        throw new Error("Error al obtener las planchas desde el servidor");
    }

    const data = (await resp.json()) as PlanchaDto[];
    return data.map(mapPlanchaDtoToPlancha);
}
