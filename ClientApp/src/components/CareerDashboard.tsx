import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "./ui/card";
import { Badge } from "./ui/badge";
import { Career } from "../types/voting";
import { ImageWithFallback } from "./figma/ImageWithFallback";
import { Users, TrendingUp, Calendar, Award, Megaphone, CheckCircle2 } from "lucide-react";

interface CareerDashboardProps {
    career: Career;
    hasVoted: boolean;
    totalVotes: number;
    participationRate: number;
}

export function CareerDashboard({
    career,
    hasVoted,
    totalVotes,
    participationRate,
}: CareerDashboardProps) {
    // ✅ Usar primero el banner definido en candidates.ts / careers.ts
    //    y si no existe, caer a una imagen genérica.
    const defaultBanner =
        "https://images.unsplash.com/photo-1693011142814-aa33d7d1535c?crop=entropy&cs=tinysrgb&fit=max&fm=jpg&q=80&w=1080";

    const careerImage = career.bannerImage || defaultBanner;

    const announcements = [
        {
            title: "Cierre de votación",
            description: "Las votaciones cierran el 15 de noviembre a las 11:59 PM",
            icon: Calendar,
            color: "text-red-600",
        },
        {
            title: "Debates estudiantiles",
            description: "Asiste a los debates de las planchas este viernes en el auditorio",
            icon: Megaphone,
            color: "text-unphu-green",
        },
        {
            title: "Resultados oficiales",
            description: "Los resultados se publicarán el 16 de noviembre",
            icon: Award,
            color: "text-blue-600",
        },
    ];

    return (
        <div className="space-y-6">
            {/* Banner de la carrera */}
            <Card className="overflow-hidden border-2 border-unphu-green/20">
                <div className="relative h-48 md:h-64 bg-gradient-to-r from-unphu-green to-unphu-green-dark">
                    <ImageWithFallback
                        src={careerImage}
                        alt={career.name}
                        className="w-full h-full object-cover opacity-30"
                    />
                    <div className="absolute inset-0 flex items-center justify-center">
                        <div className="text-center text-white px-4">
                            <div className="text-6xl md:text-8xl mb-4">{career.icon}</div>
                            <h2 className="text-2xl md:text-4xl mb-2">{career.name}</h2>
                            <p className="text-green-100">Consejo Estudiantil 2025</p>
                        </div>
                    </div>
                </div>
            </Card>

            {/* Estado de votación */}
            {hasVoted && (
                <Card className="border-2 border-green-500 bg-green-50">
                    <CardContent className="pt-6">
                        <div className="flex items-center gap-3">
                            <div className="w-12 h-12 rounded-full bg-green-500 flex items-center justify-center">
                                <CheckCircle2 className="w-6 h-6 text-white" />
                            </div>
                            <div className="flex-1">
                                <p className="text-green-900">¡Tu voto ha sido registrado!</p>
                                <p className="text-sm text-green-700">
                                    Gracias por participar en las elecciones del consejo estudiantil
                                </p>
                            </div>
                        </div>
                    </CardContent>
                </Card>
            )}

            {/* Estadísticas de participación */}
            <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
                <Card className="border-unphu-green/20">
                    <CardHeader className="pb-3">
                        <CardTitle className="text-lg flex items-center gap-2">
                            <Users className="w-5 h-5 text-unphu-green" />
                            Participación
                        </CardTitle>
                    </CardHeader>
                    <CardContent>
                        <div className="text-3xl text-unphu-green">{participationRate}%</div>
                        <p className="text-sm text-muted-foreground">de estudiantes han votado</p>
                    </CardContent>
                </Card>

                <Card className="border-unphu-green/20">
                    <CardHeader className="pb-3">
                        <CardTitle className="text-lg flex items-center gap-2">
                            <TrendingUp className="w-5 h-5 text-unphu-green" />
                            Votos registrados
                        </CardTitle>
                    </CardHeader>
                    <CardContent>
                        <div className="text-3xl text-unphu-green">{totalVotes}</div>
                        <p className="text-sm text-muted-foreground">votos en total</p>
                    </CardContent>
                </Card>

                <Card className="border-unphu-green/20">
                    <CardHeader className="pb-3">
                        <CardTitle className="text-lg flex items-center gap-2">
                            <Award className="w-5 h-5 text-unphu-green" />
                            Planchas
                        </CardTitle>
                    </CardHeader>
                    <CardContent>
                        <div className="text-3xl text-unphu-green">{career.planchas.length}</div>
                        <p className="text-sm text-muted-foreground">planchas participando</p>
                    </CardContent>
                </Card>
            </div>

            {/* Anuncios importantes */}
            <Card className="border-unphu-green/20">
                <CardHeader>
                    <CardTitle className="flex items-center gap-2">
                        <Megaphone className="w-5 h-5 text-unphu-green" />
                        Anuncios Importantes
                    </CardTitle>
                    <CardDescription>Mantente informado sobre el proceso electoral</CardDescription>
                </CardHeader>
                <CardContent className="space-y-4">
                    {announcements.map((announcement, index) => {
                        const Icon = announcement.icon;
                        return (
                            <div
                                key={index}
                                className="flex items-start gap-3 p-4 rounded-lg bg-muted/30 hover:bg-muted/50 transition-colors"
                            >
                                <div
                                    className={`w-10 h-10 rounded-full bg-white flex items-center justify-center flex-shrink-0 ${announcement.color}`}
                                >
                                    <Icon className="w-5 h-5" />
                                </div>
                                <div className="flex-1">
                                    <p className="mb-1">{announcement.title}</p>
                                    <p className="text-sm text-muted-foreground">{announcement.description}</p>
                                </div>
                            </div>
                        );
                    })}
                </CardContent>
            </Card>

            {/* Información de las planchas */}
            <Card className="border-unphu-green/20">
                <CardHeader>
                    <CardTitle className="flex items-center gap-2">
                        <Users className="w-5 h-5 text-unphu-green" />
                        Planchas en Competencia
                    </CardTitle>
                    <CardDescription>
                        {career.planchas.length} planchas compitiendo por representar a {career.name}
                    </CardDescription>
                </CardHeader>
                <CardContent>
                    <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
                        {career.planchas.map((plancha) => (
                            <div
                                key={plancha.id}
                                className="p-4 rounded-lg border-2 transition-all hover:shadow-lg"
                                style={{ borderColor: plancha.color }}
                            >
                                <div className="flex items-center gap-3 mb-3">
                                    <div
                                        className="w-12 h-12 rounded-full flex items-center justify-center text-white text-xl"
                                        style={{ backgroundColor: plancha.color }}
                                    >
                                        {plancha.number}
                                    </div>
                                    <div className="flex-1">
                                        <p className="text-sm">{plancha.name}</p>
                                    </div>
                                </div>
                                <p className="text-xs text-muted-foreground italic">
                                    "{plancha.slogan}"
                                </p>
                                <div className="mt-3">
                                    <Badge variant="outline" className="text-xs">
                                        {plancha.members.length} integrantes
                                    </Badge>
                                </div>
                            </div>
                        ))}
                    </div>
                </CardContent>
            </Card>

            {/* Proceso de votación */}
            <Card className="border-unphu-green/20 bg-gradient-to-br from-green-50 to-white">
                <CardHeader>
                    <CardTitle className="text-unphu-green">¿Cómo votar?</CardTitle>
                </CardHeader>
                <CardContent>
                    <div className="space-y-4">
                        <div className="flex items-start gap-3">
                            <div className="w-8 h-8 rounded-full bg-unphu-green text-white flex items-center justify-center flex-shrink-0">
                                1
                            </div>
                            <div>
                                <p>Revisa las planchas</p>
                                <p className="text-sm text-muted-foreground">
                                    Conoce a los candidatos, sus propuestas y planes de trabajo
                                </p>
                            </div>
                        </div>
                        <div className="flex items-start gap-3">
                            <div className="w-8 h-8 rounded-full bg-unphu-green text-white flex items-center justify-center flex-shrink-0">
                                2
                            </div>
                            <div>
                                <p>Selecciona tu plancha preferida</p>
                                <p className="text-sm text-muted-foreground">
                                    Haz clic en la plancha que mejor represente tus intereses
                                </p>
                            </div>
                        </div>
                        <div className="flex items-start gap-3">
                            <div className="w-8 h-8 rounded-full bg-unphu-green text-white flex items-center justify-center flex-shrink-0">
                                3
                            </div>
                            <div>
                                <p>Confirma tu voto</p>
                                <p className="text-sm text-muted-foreground">
                                    Revisa tu selección y confirma para registrar tu voto
                                </p>
                            </div>
                        </div>
                    </div>
                </CardContent>
            </Card>
        </div>
    );
}
