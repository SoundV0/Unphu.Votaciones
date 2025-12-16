import { useState } from "react";
import { Button } from "./components/ui/button";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "./components/ui/card";
import { Tabs, TabsContent, TabsList, TabsTrigger } from "./components/ui/tabs";
import { Alert, AlertDescription } from "./components/ui/alert";
import { LoginView } from "./components/LoginView";
import { RegisterView } from "./components/RegisterView";
import { CareerDashboard } from "./components/CareerDashboard";
import { PlanchaCard } from "./components/PlanchaCard";
import { ResultsView } from "./components/ResultsView";
import { TokenVerificationDialog } from "./components/TokenVerificationDialog";
import { careers } from "./data/candidates";
import type { Plancha, VoteResults } from "./types/voting";
import { fetchPlanchasByCareer } from "./data/api";
import {
    CheckCircle2,
    Vote as VoteIcon,
    BarChart3,
    GraduationCap,
    AlertCircle,
    LogOut,
    Home,
    Menu,
    X
} from "lucide-react";
import { toast } from "sonner";

export default function App() {
    const [view, setView] = useState<"login" | "register" | "dashboard">("login");
    const [isLoggedIn, setIsLoggedIn] = useState(false);
    const [currentTab, setCurrentTab] = useState<"home" | "vote" | "results">("home");
    const [userCareer, setUserCareer] = useState<string | null>(null); // id string del front, ej: "informatica"
    const [studentId, setStudentId] = useState<string>("");
    const [studentName, setStudentName] = useState<string>("");
    const [selectedPlancha, setSelectedPlancha] = useState<string | null>(null);
    const [hasVoted, setHasVoted] = useState(false);
    const [mobileMenuOpen, setMobileMenuOpen] = useState(false);
    const [showTokenDialog, setShowTokenDialog] = useState(false);
    const [studentEmail, setStudentEmail] = useState<string>("");

    // planchas cargadas desde el backend por carrera (clave = careerId/frontendCareerId)
    const [careerPlanchas, setCareerPlanchas] = useState<Record<string, Plancha[]>>({});

    // resultados reales (por carrera-frontId -> { planchaIdString -> votos })
    const [results, setResults] = useState<VoteResults>({});

    const activeElectionId = 1; // TODO: luego sacarlo de la BD

    const loadResultsForCareer = async (careerDbId: number) => {
        try {
            const resp = await fetch(
                `https://localhost:7005/api/votaciones/resultados-plancha?electionId=${activeElectionId}&careerId=${careerDbId}`
            );

            const data = await resp.json(); // { "12": 5, "13": 10, ... }

            setResults(prev => ({
                ...prev,
                [userCareer!]: data as Record<string, number>
            }));
        } catch (err) {
            console.error(err);
            toast.error("No se pudieron cargar los resultados desde el servidor.");
        }
    };

    // helper para cargar planchas reales desde el backend
    const loadPlanchasForCareer = async (careerCode: string) => {
        try {
            const planchas = await fetchPlanchasByCareer(careerCode);
            setCareerPlanchas(prev => ({
                ...prev,
                [careerCode]: planchas
            }));
        } catch (err) {
            console.error(err);
            toast.error("No se pudieron cargar las planchas desde el servidor. Se usarán las de prueba.");
        }
    };

    // en LoginView ya estamos llamando onLogin(frontendCareerId, matricula, nombreCompleto, correoInstitucional)
    const handleLogin = (
        careerId: string,
        studentIdValue: string,
        studentNameValue: string,
        studentEmailValue: string
    ) => {
        setUserCareer(careerId);
        setStudentId(studentIdValue);
        setStudentName(studentNameValue);
        setStudentEmail(studentEmailValue);
        setIsLoggedIn(true);
        setView("dashboard");
        toast.success(`Bienvenido/a ${studentNameValue}!`);

        // cargar planchas reales de BD para esta carrera
        loadPlanchasForCareer(careerId);
    };

    const handleRegister = () => {
        setView("register");
    };

    const handleBackToLogin = () => {
        setView("login");
    };

    const handleLogout = () => {
        setIsLoggedIn(false);
        setView("login");
        setUserCareer(null);
        setStudentId("");
        setStudentName("");
        setSelectedPlancha(null);
        setHasVoted(false);
        setCurrentTab("home");
        toast.success("Has cerrado sesión correctamente");
    };

    const handleSelectPlancha = (planchaId: string) => {
        if (!hasVoted) {
            setSelectedPlancha(planchaId);
        }
    };

    const handleSubmitVote = () => {
        if (!selectedPlancha || !userCareer) {
            toast.error("Por favor, selecciona una plancha antes de votar");
            return;
        }

        // Si luego quieres volver a usar el diálogo de token, descomenta esto:
        // setShowTokenDialog(true);

        // Por ahora llamamos directo a confirmar (ya hace el POST al backend)
        handleConfirmVote();
    };

    const handleConfirmVote = async () => {
        if (!selectedPlancha || !userCareer) {
            toast.error("No se pudo registrar el voto. Falta información.");
            return;
        }

        try {
            const response = await fetch("https://localhost:7005/api/votaciones/votar-plancha", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify({
                    electionId: activeElectionId,
                    careerCode: userCareer,            // IMPORTANTE: tu API debe aceptar careerCode (string)
                    planchaId: Number(selectedPlancha) // debe ser el PlanchaId real
                })
            });

            const data = await response.json().catch(() => ({} as any));

            if (!response.ok || data.success === false) {
                const msg = data.message ?? "No se pudo registrar el voto en el servidor.";
                toast.error(msg);
                return;
            }

            // Si el backend guardó bien, actualizamos el estado local
            const newResults = { ...results };
            if (!newResults[userCareer]) {
                newResults[userCareer] = {};
            }
            newResults[userCareer][selectedPlancha] =
                (newResults[userCareer][selectedPlancha] || 0) + 1;

            setResults(newResults);
            setHasVoted(true);
            setShowTokenDialog(false);
            toast.success("¡Tu voto ha sido registrado exitosamente!");

            setTimeout(() => {
                setCurrentTab("home");
            }, 1500);
        } catch (err) {
            console.error(err);
            toast.error("Error de conexión con el servidor al registrar el voto.");
        }
    };

    const handleCancelToken = () => {
        setShowTokenDialog(false);
    };

    // Calcular estadísticas
    const getTotalVotes = () => {
        if (!userCareer || !results[userCareer]) return 0;
        return Object.values(results[userCareer]).reduce((sum, votes) => sum + votes, 0);
    };

    const getParticipationRate = () => {
        // Simulamos un porcentaje de participación
        const totalVotes = getTotalVotes();
        const estimatedStudents = 800; // Estimación de estudiantes por carrera
        return Math.min(Math.round((totalVotes / estimatedStudents) * 100), 100);
    };

    // career base (con icono, banner, etc.) desde el mock
    const baseCareer = careers.find(c => c.id === userCareer);

    // si hay planchas cargadas desde BD para esa carrera, las usamos; si no, usamos las mock
    const currentCareer = baseCareer
        ? {
            ...baseCareer,
            planchas: careerPlanchas[baseCareer.id] ?? baseCareer.planchas
        }
        : null;

    // resultados solo de la carrera actual, con tipo correcto
    const careerResults: Record<string, number> =
        userCareer && results[userCareer] ? results[userCareer] : {};

    if (view === "register") {
        return <RegisterView onBack={handleBackToLogin} />;
    }

    if (!isLoggedIn) {
        return <LoginView careers={careers} onLogin={handleLogin} onRegister={handleRegister} />;
    }

    if (!currentCareer) {
        return null;
    }

    return (
        <div className="min-h-screen bg-gradient-to-br from-green-50 via-white to-emerald-50">
            {/* Header */}
            <div className="bg-unphu-green shadow-lg sticky top-0 z-50">
                <div className="container mx-auto px-4 py-4">
                    <div className="flex items-center justify-between">
                        <div className="flex items-center gap-3">
                            <GraduationCap className="w-8 h-8 md:w-10 md:h-10 text-white" />
                            <div>
                                <h1 className="text-white text-lg md:text-xl">
                                    {currentCareer.name} {currentCareer.icon}
                                </h1>
                                <p className="text-green-100 text-xs md:text-sm hidden sm:block">
                                    {studentName} - {studentId}
                                </p>
                            </div>
                        </div>

                        <div className="flex items-center gap-2">
                            {/* Mobile menu button */}
                            <button
                                className="md:hidden text-white p-2"
                                onClick={() => setMobileMenuOpen(!mobileMenuOpen)}
                            >
                                {mobileMenuOpen ? <X className="w-6 h-6" /> : <Menu className="w-6 h-6" />}
                            </button>

                            {/* Desktop logout button */}
                            <Button
                                variant="outline"
                                size="sm"
                                onClick={handleLogout}
                                className="hidden md:flex items-center gap-2 bg-white/10 text-white border-white/20 hover:bg-white/20"
                            >
                                <LogOut className="w-4 h-4" />
                                Cerrar sesión
                            </Button>
                        </div>
                    </div>
                </div>

                {/* Progress indicator para votación */}
                {hasVoted && (
                    <div className="bg-unphu-green-dark px-4 py-2">
                        <div className="container mx-auto">
                            <div className="flex items-center gap-3 text-white text-sm">
                                <CheckCircle2 className="w-4 h-4" />
                                <span>Has completado tu votación</span>
                            </div>
                        </div>
                    </div>
                )}
            </div>

            {/* Mobile menu */}
            {mobileMenuOpen && (
                <div className="md:hidden bg-white border-b shadow-lg">
                    <div className="container mx-auto px-4 py-4 space-y-2">
                        <p className="text-sm text-muted-foreground mb-3">
                            {studentName} - {studentId}
                        </p>
                        <Button
                            variant="outline"
                            onClick={handleLogout}
                            className="w-full justify-start"
                        >
                            <LogOut className="w-4 h-4 mr-2" />
                            Cerrar sesión
                        </Button>
                    </div>
                </div>
            )}

            {/* Main Content */}
            <div className="container mx-auto px-4 py-6 md:py-8">
                <Tabs
                    value={currentTab}
                    onValueChange={(value: string) =>
                        setCurrentTab(value as "home" | "vote" | "results")
                    }
                >
                    {/* Navigation tabs */}
                    <div className="mb-6">
                        <TabsList className="grid w-full max-w-2xl mx-auto grid-cols-3">
                            <TabsTrigger value="home" className="flex items-center gap-2">
                                <Home className="w-4 h-4" />
                                <span className="hidden sm:inline">Inicio</span>
                            </TabsTrigger>
                            <TabsTrigger value="vote" className="flex items-center gap-2">
                                <VoteIcon className="w-4 h-4" />
                                <span className="hidden sm:inline">Votar</span>
                            </TabsTrigger>
                            <TabsTrigger value="results" className="flex items-center gap-2">
                                <BarChart3 className="w-4 h-4" />
                                <span className="hidden sm:inline">Resultados</span>
                            </TabsTrigger>
                        </TabsList>
                    </div>

                    {/* Home Tab - Dashboard */}
                    <TabsContent value="home">
                        <CareerDashboard
                            career={currentCareer}
                            hasVoted={hasVoted}
                            totalVotes={getTotalVotes()}
                            participationRate={getParticipationRate()}
                        />
                    </TabsContent>

                    {/* Vote Tab */}
                    <TabsContent value="vote" className="space-y-6">
                        {/* Alertas */}
                        {hasVoted && (
                            <Alert className="bg-green-50 border-green-200">
                                <CheckCircle2 className="h-4 w-4 text-green-600" />
                                <AlertDescription className="text-green-800">
                                    Ya has emitido tu voto para {currentCareer?.name}. Puedes ver los resultados en la
                                    pestaña correspondiente.
                                </AlertDescription>
                            </Alert>
                        )}

                        {!hasVoted && (
                            <>
                                <Card className="bg-gradient-to-r from-green-50 to-emerald-50 border-green-200">
                                    <CardHeader>
                                        <CardTitle className="text-unphu-green flex items-center gap-2">
                                            <AlertCircle className="w-5 h-5" />
                                            Votación para {currentCareer?.name}
                                        </CardTitle>
                                        <CardDescription className="text-green-700">
                                            Selecciona la plancha de tu preferencia. Al votar por una plancha, estás
                                            votando por todos sus integrantes.
                                        </CardDescription>
                                    </CardHeader>
                                    <CardContent>
                                        <div className="bg-white/60 backdrop-blur-sm rounded-lg p-4 space-y-2 text-sm">
                                            <p className="text-unphu-green-dark">
                                                <strong>Recuerda:</strong> Cada plancha incluye candidatos para todos
                                                los siguientes cargos:
                                            </p>
                                            <ul className="grid grid-cols-1 sm:grid-cols-2 gap-2 text-green-800">
                                                <li className="flex items-center gap-2">
                                                    <span className="text-unphu-green">•</span>
                                                    Presidente/a
                                                </li>
                                                <li className="flex items-center gap-2">
                                                    <span className="text-unphu-green">•</span>
                                                    Vicepresidente/a
                                                </li>
                                                <li className="flex items-center gap-2">
                                                    <span className="text-unphu-green">•</span>
                                                    Secretario/a
                                                </li>
                                                <li className="flex items-center gap-2">
                                                    <span className="text-unphu-green">•</span>
                                                    Rep. área de proyectos
                                                </li>
                                                <li className="flex items-center gap-2">
                                                    <span className="text-unphu-green">•</span>
                                                    Coord. de eventos
                                                </li>
                                                <li className="flex items-center gap-2">
                                                    <span className="text-unphu-green">•</span>
                                                    Vocales 1, 2 y 3
                                                </li>
                                            </ul>
                                        </div>
                                    </CardContent>
                                </Card>

                                {selectedPlancha && (
                                    <div className="flex justify-center">
                                        <Button
                                            onClick={handleSubmitVote}
                                            size="lg"
                                            className="bg-unphu-green hover:bg-unphu-green-dark flex items-center gap-2 px-8"
                                        >
                                            <CheckCircle2 className="w-5 h-5" />
                                            Confirmar y enviar voto
                                        </Button>
                                    </div>
                                )}
                            </>
                        )}

                        {/* Planchas */}
                        <div className="grid md:grid-cols-2 xl:grid-cols-3 gap-6">
                            {currentCareer?.planchas.map(plancha => (
                                <PlanchaCard
                                    key={plancha.id}
                                    plancha={plancha}
                                    isSelected={selectedPlancha === plancha.id}
                                    onSelect={() => handleSelectPlancha(plancha.id)}
                                    hasVoted={hasVoted}
                                />
                            ))}
                        </div>

                        {!hasVoted && selectedPlancha && (
                            <div className="flex justify-center">
                                <Button
                                    onClick={handleSubmitVote}
                                    size="lg"
                                    className="bg-unphu-green hover:bg-unphu-green-dark flex items-center gap-2 px-8"
                                >
                                    <CheckCircle2 className="w-5 h-5" />
                                    Confirmar y enviar voto
                                </Button>
                            </div>
                        )}
                    </TabsContent>

                    {/* Results Tab */}
                    <TabsContent value="results">
                        <div className="mb-6">
                            <Card>
                                <CardHeader>
                                    <CardTitle>Resultados en Tiempo Real - {currentCareer?.name}</CardTitle>
                                    <CardDescription>
                                        Los resultados se actualizan automáticamente conforme se registran los votos. La
                                        plancha ganadora será la que obtenga la mayor cantidad de votos.
                                    </CardDescription>
                                </CardHeader>
                            </Card>
                        </div>
                        {currentCareer && (
                            <ResultsView
                                planchas={currentCareer.planchas}
                                results={careerResults}
                                careerName={currentCareer.name}
                            />
                        )}
                    </TabsContent>
                </Tabs>
            </div>

            {/* Footer */}
            <div className="mt-16 border-t bg-white">
                <div className="container mx-auto px-4 py-6">
                    <p className="text-center text-sm text-muted-foreground">
                        © 2025 UNPHU - Universidad Nacional Pedro Henríquez Ureña
                    </p>
                </div>
            </div>

            {/* Token Verification Dialog (si quieres activarlo de nuevo, descomenta) */}
            {/*
            {showTokenDialog && (
                <TokenVerificationDialog
                    open={showTokenDialog}
                    onConfirm={handleConfirmVote}
                    onCancel={handleCancelToken}
                    studentEmail={studentEmail}
                />
            )}
            */}
        </div>
    );
}
