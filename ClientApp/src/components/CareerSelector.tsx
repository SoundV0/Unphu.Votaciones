import { Card, CardContent } from "./ui/card";
import { Career } from "../types/voting";
import { CheckCircle2, ChevronRight } from "lucide-react";

interface CareerSelectorProps {
  careers: Career[];
  selectedCareer: string | null;
  onSelectCareer: (careerId: string) => void;
  votedCareers: Set<string>;
}

export function CareerSelector({ 
  careers, 
  selectedCareer, 
  onSelectCareer,
  votedCareers 
}: CareerSelectorProps) {
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 gap-4">
      {careers.map((career) => {
        const isSelected = selectedCareer === career.id;
        const hasVoted = votedCareers.has(career.id);
        
        return (
          <Card
            key={career.id}
            className={`cursor-pointer transition-all duration-300 hover:shadow-lg hover:scale-[1.02] ${
              isSelected 
                ? 'border-unphu-green border-3 shadow-xl bg-unphu-green/5' 
                : 'border-2 hover:border-unphu-green/50'
            } ${hasVoted ? 'bg-green-50' : ''}`}
            onClick={() => onSelectCareer(career.id)}
          >
            <CardContent className="p-6">
              <div className="flex flex-col items-center text-center space-y-3">
                {/* Icono de la carrera */}
                <div className="w-16 h-16 rounded-full bg-unphu-green/10 flex items-center justify-center text-4xl">
                  {career.icon}
                </div>
                
                {/* Nombre de la carrera */}
                <div className="flex-1">
                  <p className="text-center leading-tight">{career.name}</p>
                </div>

                {/* Estado de votación */}
                <div className="flex items-center gap-2 text-sm">
                  {hasVoted ? (
                    <>
                      <CheckCircle2 className="w-4 h-4 text-unphu-green" />
                      <span className="text-unphu-green">Voto registrado</span>
                    </>
                  ) : (
                    <>
                      <ChevronRight className="w-4 h-4 text-muted-foreground" />
                      <span className="text-muted-foreground">Votar</span>
                    </>
                  )}
                </div>
              </div>
            </CardContent>
          </Card>
        );
      })}
    </div>
  );
}
