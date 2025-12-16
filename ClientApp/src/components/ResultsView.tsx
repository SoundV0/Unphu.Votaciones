import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "./ui/card";
import { Progress } from "./ui/progress";
import { Button } from "./ui/button";
import { Plancha, VoteResults } from "../types/voting";
import { BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, Legend, ResponsiveContainer, Cell, PieChart, Pie } from 'recharts';
import { Trophy, Medal, Award, Users, TrendingUp, FileText, Download } from "lucide-react";
import { toast } from "sonner@2.0.3";

interface ResultsViewProps {
  planchas: Plancha[];
  results: { [planchaId: string]: number };
  careerName: string;
}

// Función para generar avatar con iniciales (igual que en PlanchaCard)
const getAvatarColor = (index: number): string => {
  const colors = [
    '#16a34a', // verde
    '#2563eb', // azul
    '#dc2626', // rojo
    '#f59e0b', // naranja
    '#8b5cf6', // púrpura
    '#0891b2', // cyan
    '#db2777', // rosa
    '#65a30d', // lima
  ];
  return colors[index % colors.length];
};

const getInitials = (name: string): string => {
  const words = name.split(' ');
  if (words.length >= 2) {
    return (words[0][0] + words[1][0]).toUpperCase();
  }
  return words[0].substring(0, 2).toUpperCase();
};

export function ResultsView({ planchas, results, careerName }: ResultsViewProps) {
  const getTotalVotes = () => {
    return Object.values(results).reduce((sum, votes) => sum + votes, 0);
  };

  const getPercentage = (planchaId: string) => {
    const total = getTotalVotes();
    if (total === 0) return 0;
    const votes = results[planchaId] || 0;
    return (votes / total) * 100;
  };

  const getWinner = () => {
    let maxVotes = 0;
    let winnerId = null;
    
    Object.entries(results).forEach(([planchaId, votes]) => {
      if (votes > maxVotes) {
        maxVotes = votes;
        winnerId = planchaId;
      }
    });
    
    return winnerId;
  };

  const getRankIcon = (index: number) => {
    switch (index) {
      case 0:
        return <Trophy className="w-6 h-6 text-yellow-500" />;
      case 1:
        return <Medal className="w-6 h-6 text-gray-400" />;
      case 2:
        return <Award className="w-6 h-6 text-amber-600" />;
      default:
        return null;
    }
  };

  const totalVotes = getTotalVotes();
  const winnerId = getWinner();

  const sortedPlanchas = [...planchas].sort((a, b) => {
    const votesA = results[a.id] || 0;
    const votesB = results[b.id] || 0;
    return votesB - votesA;
  });

  const chartData = sortedPlanchas.map((plancha) => ({
    name: `Plancha ${plancha.number}`,
    fullName: plancha.name,
    votos: results[plancha.id] || 0,
    percentage: getPercentage(plancha.id).toFixed(1),
    color: plancha.color
  }));

  const pieData = chartData.map((data) => ({
    name: data.name,
    value: data.votos,
    color: data.color
  }));

  const handleGenerateReport = () => {
    toast.success('Generando reporte de elección...');
    
    // Simular generación de reporte
    setTimeout(() => {
      // En producción, aquí generarías un PDF o descargarías un archivo
      const reportData = {
        carrera: careerName,
        fecha: new Date().toLocaleDateString('es-DO'),
        totalVotos: totalVotes,
        planchas: sortedPlanchas.map(p => ({
          numero: p.number,
          nombre: p.name,
          votos: results[p.id] || 0,
          porcentaje: getPercentage(p.id).toFixed(2)
        }))
      };
      
      console.log('Reporte generado:', reportData);
      toast.success('Reporte generado exitosamente');
    }, 1500);
  };

  return (
    <div className="space-y-8">
      {/* Resumen general */}
      <Card>
        <CardHeader>
          <div className="flex items-center justify-between flex-wrap gap-4">
            <div>
              <CardTitle className="flex items-center gap-2">
                <TrendingUp className="w-6 h-6 text-unphu-green" />
                Resultados - {careerName}
              </CardTitle>
              <CardDescription>
                Total de votos registrados: {totalVotes}
              </CardDescription>
            </div>
            <Button
              onClick={handleGenerateReport}
              className="bg-unphu-green hover:bg-unphu-green-dark"
            >
              <FileText className="w-4 h-4 mr-2" />
              Generar Reporte
            </Button>
          </div>
        </CardHeader>
        <CardContent>
          <div className="grid md:grid-cols-2 gap-6">
            {/* Gráfico de barras */}
            <div>
              <p className="mb-4 text-center">Distribución de votos</p>
              <div className="h-64">
                <ResponsiveContainer width="100%" height="100%">
                  <BarChart data={chartData}>
                    <CartesianGrid strokeDasharray="3 3" />
                    <XAxis dataKey="name" />
                    <YAxis />
                    <Tooltip />
                    <Bar dataKey="votos" name="Votos">
                      {chartData.map((entry, index) => (
                        <Cell key={`cell-${index}`} fill={entry.color} />
                      ))}
                    </Bar>
                  </BarChart>
                </ResponsiveContainer>
              </div>
            </div>

            {/* Gráfico circular */}
            <div>
              <p className="mb-4 text-center">Porcentaje de votos</p>
              <div className="h-64">
                <ResponsiveContainer width="100%" height="100%">
                  <PieChart>
                    <Pie
                      data={pieData}
                      cx="50%"
                      cy="50%"
                      labelLine={false}
                      label={(entry) => `${entry.name}: ${((entry.value / totalVotes) * 100).toFixed(1)}%`}
                      outerRadius={80}
                      fill="#8884d8"
                      dataKey="value"
                    >
                      {pieData.map((entry, index) => (
                        <Cell key={`cell-${index}`} fill={entry.color} />
                      ))}
                    </Pie>
                    <Tooltip />
                  </PieChart>
                </ResponsiveContainer>
              </div>
            </div>
          </div>
        </CardContent>
      </Card>

      {/* Resultados por plancha */}
      <div className="space-y-6">
        {sortedPlanchas.map((plancha, index) => {
          const votes = results[plancha.id] || 0;
          const percentage = getPercentage(plancha.id);
          const isWinner = plancha.id === winnerId && totalVotes > 0;

          return (
            <Card
              key={plancha.id}
              className={`${
                isWinner ? 'border-4 shadow-xl' : 'border-2'
              }`}
              style={{ 
                borderColor: isWinner ? plancha.color : undefined,
                backgroundColor: isWinner ? `${plancha.color}08` : undefined
              }}
            >
              <CardHeader 
                className="text-white"
                style={{ backgroundColor: plancha.color }}
              >
                <div className="flex items-center justify-between flex-wrap gap-4">
                  <div className="flex items-center gap-3">
                    {getRankIcon(index)}
                    <div>
                      <CardTitle className="text-white flex items-center gap-2 flex-wrap">
                        Plancha {plancha.number} - {plancha.name}
                        {isWinner && (
                          <Trophy className="w-5 h-5 animate-pulse" />
                        )}
                      </CardTitle>
                      <p className="text-white/90 text-sm">{plancha.slogan}</p>
                    </div>
                  </div>
                  <div className="text-right">
                    <div className="text-3xl">{votes}</div>
                    <p className="text-sm text-white/90">votos</p>
                  </div>
                </div>
              </CardHeader>

              <CardContent className="pt-6">
                <div className="space-y-6">
                  {/* Barra de progreso */}
                  <div>
                    <div className="flex items-center justify-between mb-2">
                      <p>Porcentaje de votos</p>
                      <p>{percentage.toFixed(2)}%</p>
                    </div>
                    <Progress 
                      value={percentage} 
                      className="h-4"
                      style={{
                        '--progress-background': plancha.color
                      } as React.CSSProperties}
                    />
                  </div>

                  {/* Integrantes de la plancha */}
                  <div>
                    <div className="flex items-center gap-2 mb-3">
                      <Users className="w-5 h-5" style={{ color: plancha.color }} />
                      <p>Integrantes de la plancha</p>
                    </div>
                    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-3">
                      {plancha.members.map((member, idx) => (
                        <div 
                          key={idx} 
                          className="flex items-center gap-3 p-3 rounded-lg border bg-card"
                        >
                          <div
                            className="w-12 h-12 rounded-full flex items-center justify-center flex-shrink-0"
                            style={{ backgroundColor: getAvatarColor(idx) }}
                          >
                            <p className="text-white text-sm font-bold">{getInitials(member.name)}</p>
                          </div>
                          <div className="flex-1 min-w-0">
                            <p className="text-sm truncate">{member.position}</p>
                            <p className="text-xs text-muted-foreground truncate">{member.year}</p>
                          </div>
                        </div>
                      ))}
                    </div>
                  </div>

                  {/* Propuestas */}
                  <div>
                    <p className="mb-2">Propuestas principales</p>
                    <ul className="grid sm:grid-cols-2 gap-2">
                      {plancha.proposals.map((proposal, idx) => (
                        <li 
                          key={idx} 
                          className="text-sm text-muted-foreground flex items-start gap-2"
                        >
                          <span 
                            className="mt-1 flex-shrink-0" 
                            style={{ color: plancha.color }}
                          >
                            •
                          </span>
                          <span>{proposal}</span>
                        </li>
                      ))}
                    </ul>
                  </div>
                </div>
              </CardContent>
            </Card>
          );
        })}
      </div>
    </div>
  );
}