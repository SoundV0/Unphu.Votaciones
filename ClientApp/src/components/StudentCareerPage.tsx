import * as React from "react";
import { useState } from "react";
import { Career } from "../types/voting";
import { CareerDashboard } from "./CareerDashboard";
import { PlanchaCard } from "./PlanchaCard";
import { ResultsView } from "./ResultsView";
import { Button } from "./ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "./ui/card";
import { Tabs, TabsList, TabsTrigger, TabsContent } from "./ui/tabs";
import { LogOut, Vote, BarChart3, LayoutDashboard } from "lucide-react";

interface StudentCareerPageProps {
    studentName: string;
    matricula: string;
    career: Career;
    onLogout: () => void;
}

export function StudentCareerPage({
    studentName,
    matricula,
    career,
    onLogout,
}: StudentCareerPageProps) {
    const [selectedPlanchaId, setSelectedPlanchaId] = useState<string | null>(null);
    const [hasVoted, setHasVoted] = useState(false);
    const [results, setResults] = useState<{ [planchaId: string]: number }>(() => {
        const initial: { [key: string]: number } = {};
        (career.planchas || []).forEach((p) => (initial[p.id] = 0));
        return initial;
    });

    const totalVotes = Object.values(results).reduce((sum, v) => sum + v, 0);
    const participationRate = totalVotes; // luego lo cambiamos por porcentaje real

    const handleConfirmVote = () => {
        if (!selectedPlanchaId || hasVoted) return;

        setResults((prev) => ({
            ...prev,
            [selectedPlanchaId]: (prev[selectedPlanchaId] || 0) + 1,
        }));
        setHasVoted(true);
    };

    return (
        <div className="min-h-screen bg-gradient-to-br from-green-50 via-white to-emerald-50">
            {/* HEADER estilo UNPHU */}
            <header className="bg-unphu-green text-white">
                <div className="container mx-auto px-4 py-4 flex items-center justify-between gap-4">
                    <div className="flex items-center gap-3">
                        <div className="w-10 h-10 bg-white/20 rounded-full flex items-center justify-center">
                            <span className="text-2xl">{career.icon}</span>
                        </div>
                        <div>
                            <p className="text-sm text-green-100">UNPHU · Sistema de Votación Electoral</p>
                            <h1 className="text-lg font-semibold">
                                {career.name} · Consejo Estudiantil 2025
                            </h1>
                        </div>
                    </div>
                    <div className="flex items-center gap-4 text-sm">
                        <div className="text-right">
                            <p className="font-medium">Hola, {studentName}</p>
                            <p className="text-green-100 text-xs">Matrícula: {matricula}</p>
                        </div>
                        <Button
                            variant="outline"
                            className="border-white/60 text-white hover:bg-white/10"
                            onClick={onLogout}
                        >
                            <LogOut className="w-4 h-4 mr-1" />
                            Cerrar sesión
                        </Button>
                    </div>
                </div>
            </header>

            {/* CONTENIDO – Tabs al estilo Figma */}
            <main className="container mx-auto px-4 py-8">
                <Tabs defaultValue="resumen" className="space-y-6">
                    <TabsList className="bg-white shadow-sm border">
                        <TabsTrigger value="resumen" className="flex items-center gap-2">
                            <LayoutDashboard className="w-4 h-4" />
                            Resumen
                        </TabsTrigger>
                        <TabsTrigger value="votar" className="flex items-center gap-2">
                            <Vote className="w-4 h-4" />
                            Votar
                        </TabsTrigger>
                        <TabsTrigger value="resultados" className="flex items-center gap-2">
                            <BarChart3 className="w-4 h-4" />
                            Resultados
                        </TabsTrigger>
                    </TabsList>

                    {/* TAB RESUMEN – usa tu CareerDashboard de Figma */}
                    <TabsContent value="resumen" className="space-y-6">
                        <CareerDashboard
                            career={career}
                            hasVoted={hasVoted}
                            totalVotes={totalVotes}
                            participationRate={participationRate}
                        />
                    </TabsContent>

                    {/* TAB VOTAR – usa PlanchaCard de Figma */}
                    <TabsContent value="votar" className="space-y-6">
                        <Card className="border-unphu-green/20">
                            <CardHeader>
                                <CardTitle>Elige tu plancha</CardTitle>
                            </CardHeader>
                            <CardContent className="space-y-6">
                                <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
                                    {(career.planchas || []).map((p) => (
                                        <PlanchaCard
                                            key={p.id}
                                            plancha={p}
                                            isSelected={selectedPlanchaId === p.id}
                                            onSelect={() => setSelectedPlanchaId(p.id)}
                                            hasVoted={hasVoted}
                                        />
                                    ))}
                                </div>

                                <div className="flex justify-end gap-3">
                                    <Button
                                        className="bg-unphu-green hover:bg-unphu-green-dark"
                                        disabled={!selectedPlanchaId || hasVoted}
                                        onClick={handleConfirmVote}
                                    >
                                        Confirmar voto
                                    </Button>
                                </div>
                            </CardContent>
                        </Card>
                    </TabsContent>

                    {/* TAB RESULTADOS – usa ResultsView de Figma */}
                    <TabsContent value="resultados">
                        <ResultsView
                            planchas={career.planchas || []}
                            results={results}
                            careerName={career.name}
                        />
                    </TabsContent>
                </Tabs>
            </main>
        </div>
    );
}
